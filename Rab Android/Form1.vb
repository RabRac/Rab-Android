Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Threading.Tasks

Public Class Form1
    Private learnedFile As String = "Learned.txt"
    Private learnedWordsFile As String = "LearnedWords.txt"
    Private minedFile As String = "Mined.txt"
    Private learnedPairsFile As String = "LearnedPairs.txt"
    Private pendingFile As String = "PendingQuestion.txt"
    Private lastGeneratedSentence As String = Nothing ' For correction
    Private lastCorrectedSentence As String = Nothing ' For correction and response

    Private userName As String = ""
    Private userNameFile As String = "UserName.txt"

    ' --- CACHE FIELDS ---
    Private learnedWordsCache As New HashSet(Of String) ' Case-sensitive
    Private learnedSentencesCache As New List(Of String)

    ' Synonym dictionary loaded from LearnedWords.txt
    Private synonymDict As New Dictionary(Of String, List(Of String)) ' Case-sensitive

    ' --- DIARY FEATURE FIELDS ---
    Private diaryMode As Boolean = False
    Private diaryBuffer As New List(Of String)
    Private diaryFile As String = "diary.txt"
    Private diaryKey As String = "SimpleKey123" ' For XOR encryption

    ' --- ANTIVIRUS CACHE FIELD ---
    Private virusSignaturesCache As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

    ' --- CACHE LOADERS ---
    Private Sub ReloadLearnedWords()
        learnedWordsCache.Clear()
        If File.Exists(learnedWordsFile) Then
            For Each w In File.ReadAllLines(learnedWordsFile)
                If Not String.IsNullOrWhiteSpace(w) AndAlso Not IsNumber(w.Trim()) Then
                    learnedWordsCache.Add(w)
                End If
            Next
        End If
    End Sub
    Private Sub ReloadLearnedSentences()
        learnedSentencesCache.Clear()
        If File.Exists(learnedFile) Then
            learnedSentencesCache.AddRange(File.ReadAllLines(learnedFile).Where(Function(s) Not String.IsNullOrWhiteSpace(s)))
        End If
    End Sub

    ' Load synonyms from LearnedWords.txt (one group per line, comma-separated)
    Private Sub LoadSynonymDictionary()
        synonymDict.Clear()
        If File.Exists(learnedWordsFile) Then
            For Each line In File.ReadAllLines(learnedWordsFile)
                Dim words = line.Split({","c}, StringSplitOptions.RemoveEmptyEntries).Select(Function(w) w.Trim()).Where(Function(w) w <> "").ToList()
                For Each word In words
                    If Not synonymDict.ContainsKey(word) Then
                        synonymDict(word) = words.Where(Function(w) Not w.Equals(word, StringComparison.OrdinalIgnoreCase)).ToList()
                    End If
                Next
            Next
        End If
    End Sub

    ' Helper to append text and auto-scroll
    Private Sub AppendAndScroll(text As String)
        RichViewScreen.AppendText(text)
        RichViewScreen.SelectionStart = RichViewScreen.TextLength
        RichViewScreen.ScrollToCaret()
        RichViewScreen.Refresh() ' Force redraw to ensure scroll
    End Sub

    ' Sanitize user input to prevent file injection/corruption
    Private Function SanitizeInput(input As String) As String
        If input Is Nothing Then Return ""
        Dim sanitized = input.Replace(vbCr, " ").Replace(vbLf, " ").Replace("|", "¦").Trim()
        Return sanitized
    End Function

    ' Helper to check if a string is a number
    Private Function IsNumber(text As String) As Boolean
        Dim n As Double
        Return Double.TryParse(text, n)
    End Function

    ' --- CHAT HISTORY FIELDS ---
    Private chatHistory As New List(Of String)()
    Private chatHistoryIndex As Integer = -1

    Private Sub ButtonSend_Click(sender As Object, e As EventArgs) Handles ButtonSend.Click
        ' --- ADD USER FEATURE ---
        Dim input As String = TextBoxSend.Text.Trim()
        Dim lowerInput = input.ToLower()

        ' --- CHAT HISTORY: Add to history if not empty and not duplicate of last ---
        If Not String.IsNullOrWhiteSpace(input) Then
            If chatHistory.Count = 0 OrElse Not String.Equals(chatHistory.Last(), input, StringComparison.Ordinal) Then
                chatHistory.Add(input)
            End If
            chatHistoryIndex = chatHistory.Count ' Reset index to after last
        End If


        ' --- SPELLING CORRECTION ---
        ReloadLearnedWords() ' Ensure cache is up to date
        ' Build knownWordsList by splitting all lines by comma, trimming, and lowercasing
        Dim knownWordsList As New List(Of String)
        If File.Exists(learnedWordsFile) Then
            For Each line In File.ReadAllLines(learnedWordsFile)
                Dim words = line.Split({","c}, StringSplitOptions.RemoveEmptyEntries)
                For Each w In words
                    Dim trimmed = w.Trim() ' Case-sensitive
                    If Not String.IsNullOrWhiteSpace(trimmed) AndAlso Not IsNumber(trimmed) Then
                        knownWordsList.Add(trimmed)
                    End If
                Next
            Next
        End If
        ' Remove apostrophe from split delimiters to preserve contractions like "I'm"
        Dim inputWords = input.Split({" "c, "."c, ","c, "!"c, "?"c, ";"c, ":"c, Chr(34), "-"c, "_"c, "("c, ")"c, "["c, "]"c, "{"c, "}"c}, StringSplitOptions.RemoveEmptyEntries)
        Dim filteredWords As New List(Of String)()
        For Each w In inputWords
            Dim corrected = CorrectSpelling(w.ToLower(), knownWordsList)
            filteredWords.Add(corrected)
        Next
        ' Remove consecutive repeated words
        Dim finalWords As New List(Of String)()
        For Each word In filteredWords
            If finalWords.Count = 0 OrElse Not String.Equals(finalWords.Last(), word, StringComparison.OrdinalIgnoreCase) Then
                finalWords.Add(word)
            End If
        Next
        Dim correctedSentence = String.Join(" ", finalWords)
        Dim wasCorrected = Not String.Equals(input.Trim(), correctedSentence.Trim(), StringComparison.OrdinalIgnoreCase)
        If wasCorrected Then
            ' Log original and corrected sentences
            Dim logFile As String = "CorrectionLog.txt"
            Dim logEntry As String = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Original: {input} | Corrected: {correctedSentence}{vbCrLf}"
            File.AppendAllText(logFile, logEntry)
        End If
        ' Always use the corrected sentence for further processing
        input = correctedSentence
        lowerInput = input.ToLower()
        ' --- LOAD USER LIST FEATURE ---
        If lowerInput = "load user list" Then
            SelectUser()
            TextBoxSend.Clear()
            Return
        End If
        If lowerInput.StartsWith("add user ") Then
            Dim newUser = input.Substring(9).Trim()
            If String.IsNullOrWhiteSpace(newUser) Then
                AppendAndScroll("No user name entered. Usage: Add User <UserName>" & vbCrLf)
                TextBoxSend.Clear()
                Return
            End If
            Dim userList As New List(Of String)
            If File.Exists(userNameFile) Then
                userList.AddRange(File.ReadAllLines(userNameFile).Where(Function(u) Not String.IsNullOrWhiteSpace(u)))
            End If
            If userList.Any(Function(u) u.Equals(newUser, StringComparison.OrdinalIgnoreCase)) Then
                AppendAndScroll($"User '{newUser}' already exists." & vbCrLf)
            Else
                File.AppendAllText(userNameFile, newUser & vbCrLf)
                AppendAndScroll($"User '{newUser}' added to the user list." & vbCrLf)
                ' Immediately reload user selection dialog
                SelectUser()
            End If
            TextBoxSend.Clear()
            Return
        End If

        ' --- DELETE USER FEATURE ---
        If lowerInput.StartsWith("delete user ") Then
            Dim delUser = input.Substring(11).Trim()
            If String.IsNullOrWhiteSpace(delUser) Then
                AppendAndScroll("No user name entered. Usage: Delete User <UserName>" & vbCrLf)
                TextBoxSend.Clear()
                Return
            End If
            Dim userList As New List(Of String)
            If File.Exists(userNameFile) Then
                userList.AddRange(File.ReadAllLines(userNameFile).Where(Function(u) Not String.IsNullOrWhiteSpace(u)))
            End If
            Dim removed = userList.RemoveAll(Function(u) u.Equals(delUser, StringComparison.OrdinalIgnoreCase))
            If removed > 0 Then
                File.WriteAllLines(userNameFile, userList)
                AppendAndScroll($"User '{delUser}' deleted from the user list." & vbCrLf)
            Else
                AppendAndScroll($"User '{delUser}' not found in the user list." & vbCrLf)
            End If
            TextBoxSend.Clear()
            Return
        End If

        ' --- DIARY FEATURE HANDLING ---
        If diaryMode Then
            If lowerInput = "end diary" Then
                diaryMode = False
                diaryBuffer.Clear()
                AppendAndScroll("Diary mode ended. Back to chat mode." & vbCrLf)
                TextBoxSend.Clear()
                Return
            Else
                ' Prompt for title if not already in buffer
                Dim title As String = Nothing
                If diaryBuffer.Count = 0 Then
                    title = InputBox("Enter a title for this diary entry:", "Diary Title").Trim()
                    If String.IsNullOrWhiteSpace(title) Then
                        AppendAndScroll("No title entered. Diary entry not saved." & vbCrLf)
                        TextBoxSend.Clear()
                        Return
                    End If
                    ' Check if title is in learnedWordsCache (case-insensitive)
                    If Not learnedWordsCache.Contains(title) Then
                        File.AppendAllText(learnedWordsFile, title & vbCrLf)
                        learnedWordsCache.Add(title)
                    End If
                    diaryBuffer.Add(title)
                Else
                    title = diaryBuffer(0)
                End If
                ' Save each diary entry immediately, with date/time and title (do NOT spell-correct title)
                Dim entryText = input ' Optionally, you can apply spell correction to entryText if desired
                Dim datedEntry As String = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{SanitizeInput(title)}] {entryText}"
                Dim encrypted = EncryptDiaryText(datedEntry)
                File.AppendAllText(diaryFile, encrypted & vbCrLf)
                AppendAndScroll("[Diary Saved] " & datedEntry & vbCrLf)
                TextBoxSend.Clear()
                diaryBuffer.Clear() ' Reset buffer for next entry
                Return
            End If
        End If
        If lowerInput = "add diary" Then
            diaryMode = True
            diaryBuffer.Clear()
            AppendAndScroll("Diary mode started. Type your diary entry. You will be prompted for a title for each entry. Use 'End Diary' to exit." & vbCrLf)
            TextBoxSend.Clear()
            Return
        ElseIf lowerInput = "list diary" Then
            RichViewScreen.Clear()
            If File.Exists(diaryFile) Then
                Dim lines = File.ReadAllLines(diaryFile)
                If lines.Length > 0 Then
                    AppendAndScroll("Diary Entries:" & vbCrLf)
                    For Each line In lines
                        Dim entry = DecryptDiaryText(line)
                        AppendAndScroll(entry & vbCrLf)
                    Next
                Else
                    AppendAndScroll("Diary is empty." & vbCrLf)
                End If
            Else
                AppendAndScroll("Diary is empty." & vbCrLf)
            End If
            TextBoxSend.Clear()
            Return
        ElseIf lowerInput.StartsWith("delete diary ") Then
            Dim searchTitle As String = input.Substring(12).Trim()
            If String.IsNullOrWhiteSpace(searchTitle) Then
                AppendAndScroll("No title entered. Usage: Delete Diary <title>" & vbCrLf)
                TextBoxSend.Clear()
                Return
            End If
            If Not File.Exists(diaryFile) Then
                AppendAndScroll("Diary is empty. Nothing to delete." & vbCrLf)
                TextBoxSend.Clear()
                Return
            End If
            Dim lines = File.ReadAllLines(diaryFile)
            Dim decrypted = lines.Select(Function(l) DecryptDiaryText(l)).ToList()
            Dim remaining = New List(Of String)()
            Dim deletedCount As Integer = 0
            For i = 0 To decrypted.Count - 1
                Dim entry = decrypted(i)
                Dim toDelete As Boolean = False
                ' Look for [title] after timestamp
                Dim match = Regex.Match(entry, "^\[\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}\] \[(.*?)\] ")
                If match.Success AndAlso match.Groups(1).Value.Equals(searchTitle, StringComparison.OrdinalIgnoreCase) Then
                    toDelete = True
                End If
                If Not toDelete Then
                    remaining.Add(lines(i))
                Else
                    deletedCount += 1
                End If
            Next
            File.WriteAllLines(diaryFile, remaining)
            If deletedCount > 0 Then
                AppendAndScroll($"Deleted {deletedCount} diary entr" & If(deletedCount = 1, "y", "ies") & $" with title: '{searchTitle}'" & vbCrLf)
            Else
                AppendAndScroll($"No diary entries found with title: '{searchTitle}'" & vbCrLf)
            End If
            TextBoxSend.Clear()
            Return
        End If

        ' --- Handle response to corrected sentence first ---
        If Not String.IsNullOrEmpty(lastCorrectedSentence) Then
            Dim response As String = TextBoxSend.Text.Trim()
            Dim sanitizedResponse = SanitizeInput(response)
            If Not String.IsNullOrWhiteSpace(sanitizedResponse) Then
                File.AppendAllText(learnedPairsFile, SanitizeInput(lastCorrectedSentence) & "|" & sanitizedResponse & vbCrLf)
                AppendAndScroll("Learned response: '" & sanitizedResponse & "' for corrected sentence: '" & lastCorrectedSentence & "'" & vbCrLf)
                File.AppendAllText(minedFile, "[PAIR] " & SanitizeInput(lastCorrectedSentence) & "|" & sanitizedResponse & vbCrLf)
                UpdateStatus("Learned response for correction: " & sanitizedResponse)
            Else
                AppendAndScroll("No response entered. Please provide a response to continue learning." & vbCrLf)
                UpdateStatus("No response entered for corrected sentence.")
            End If
            lastCorrectedSentence = Nothing
            TextBoxSend.Clear()
            Return
        End If

        If CheckBox1.Checked Then
            AppendAndScroll("[Learning Mode] Enter a sentence for the AI to learn." & vbCrLf)
            ' Learning mode: teach the sentence
            LearnSentences_Click(sender, e)
            Return
        Else
            AppendAndScroll("[Chat Mode] Ask the AI a question or chat." & vbCrLf)
        End If

        ' --- APPOINTMENT FEATURE: handle before chat logic ---
        ' Use lowerInput from above, do not redeclare
        If input.Equals("add appointment", StringComparison.OrdinalIgnoreCase) _
            OrElse input.Equals("check appointment", StringComparison.OrdinalIgnoreCase) _
            OrElse input.Equals("list appointment feature", StringComparison.OrdinalIgnoreCase) _
            OrElse lowerInput = "list appointment" _
            OrElse lowerInput.StartsWith("delete appointment ") Then
            HandleAppointmentFeature(input)
            TextBoxSend.Clear()
            Return
        End If

        ' Show user input in chat
        AppendAndScroll("You: " & input & vbCrLf)

        ' --- Helper: Handle email detection and storage ---
        Dim emailPattern As String = "^[A-Za-z0-9._%+-]+@[A-ZaZ0-9.-]+\\.[A-ZaZ]{2,}$"
        If Regex.IsMatch(input, emailPattern) Then
            Dim emailFile As String = "LearnedEmails.txt"
            Dim knownEmails As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            If File.Exists(emailFile) Then
                For Each line In File.ReadAllLines(emailFile)
                    knownEmails.Add(line.Trim())
                Next
            End If
            Dim sanitizedInput = SanitizeInput(input)
            If knownEmails.Contains(sanitizedInput) Then
                AppendAndScroll("AI: I remember that email!" & vbCrLf)
            Else
                AppendAndScroll("AI: Is that your email?" & vbCrLf)
                File.AppendAllText(emailFile, sanitizedInput & vbCrLf)
            End If
            File.AppendAllText(minedFile, "[EMAIL] " & sanitizedInput & vbCrLf)
            TextBoxSend.Clear()
            Return
        End If

        ' --- Helper: Handle time/date questions ---
        If lowerInput.Contains("time") Then
            Dim currentTime = DateTime.Now.ToString("hh:mm:ss tt")
            AppendAndScroll("AI answer: The current time is " & currentTime & vbCrLf)
            File.AppendAllText(minedFile, $"[ANSWER] The current time is {currentTime}" & vbCrLf)
            TextBoxSend.Clear()
            Return
        ElseIf lowerInput.Contains("date") Then
            Dim currentDate = DateTime.Now.ToString("yyyy-MM-dd")
            AppendAndScroll("AI answer: Today's date is " & currentDate & vbCrLf)
            File.AppendAllText(minedFile, $"[ANSWER] Today's date is {currentDate}" & vbCrLf)
            TextBoxSend.Clear()
            Return
        End If

        ' --- CHAT MODE: Only answer if known, do not learn ---
        Dim matchInfo As String = ""
        Dim answer As String = FindChatAnswer(input, matchInfo)
        If answer IsNot Nothing Then
            AppendAndScroll("AI answer: " & answer & vbCrLf)
            File.AppendAllText(minedFile, "[ANSWER] " & SanitizeInput(answer) & vbCrLf)
            UpdateStatus(matchInfo)
        Else
            AppendAndScroll("AI does not know the answer yet." & vbCrLf)
            ' Learn from unknowns: prompt user to teach
            Dim teach = InputBox("What should the AI answer to: " & input, "Teach AI")
            Dim sanitizedTeach = SanitizeInput(teach)
            If Not String.IsNullOrWhiteSpace(sanitizedTeach) Then
                File.AppendAllText(learnedPairsFile, SanitizeInput(input.Trim()) & "|" & sanitizedTeach & vbCrLf)
                AppendAndScroll("AI learned: '" & input & "' -> '" & teach & "'" & vbCrLf)
                UpdateStatus("Learned new response: " & sanitizedTeach)
            Else
                UpdateStatus("No response entered for unknown input.")
            End If
        End If

        ' --- Auto-reply to "thank you" anywhere in the input ---
        If input.ToLower().Contains("thank you") Then
            AppendAndScroll("AI: You're welcome!" & vbCrLf)
            File.AppendAllText(minedFile, "[ANSWER] You're welcome!" & vbCrLf)
            UpdateStatus("Auto-replied to thank you.")
            TextBoxSend.Clear()
            Return
        End If

        TextBoxSend.Clear()

        ' --- Remember every word in user chat input ---
        Dim chatWords = input.Split({" "c, "."c, ","c, "!"c, "?"c, ";"c, ":"c, "'"c, Chr(34), "-"c, "_"c, "("c, ")"c, "["c, "]"c, "{"c, "}"c}, StringSplitOptions.RemoveEmptyEntries)
        Dim existingChatWords As New HashSet(Of String)(learnedWordsCache) ' Case-sensitive
        Dim learnedNumbersFile As String = "LearnedNumbers.txt"
        Dim existingNumbers As New HashSet(Of String) ' Case-sensitive
        If File.Exists(learnedNumbersFile) Then
            For Each line In File.ReadAllLines(learnedNumbersFile)
                existingNumbers.Add(line.Trim())
            Next
        End If
        Using chatWriter As New StreamWriter(learnedWordsFile, True)
            Using numberWriter As New StreamWriter(learnedNumbersFile, True)
                For Each word In chatWords
                    Dim cleanWord = SanitizeInput(word.Trim())
                    If IsNumber(cleanWord) Then
                        If Not existingNumbers.Contains(cleanWord) AndAlso Not String.IsNullOrWhiteSpace(cleanWord) Then
                            numberWriter.WriteLine(cleanWord)
                            File.AppendAllText(minedFile, "[NUMBER] " & cleanWord & vbCrLf)
                            existingNumbers.Add(cleanWord)
                        End If
                    Else
                        If Not existingChatWords.Contains(cleanWord) AndAlso Not String.IsNullOrWhiteSpace(cleanWord) Then
                            chatWriter.WriteLine(cleanWord)
                            learnedWordsCache.Add(cleanWord)
                            File.AppendAllText(minedFile, "[WORD] " & cleanWord & vbCrLf)
                            existingChatWords.Add(cleanWord)
                        End If
                    End If
                Next
            End Using
        End Using
    End Sub

    ' --- Update cache when learning a new word ---


    ' --- Update cache when learning a new sentence ---




    Private Sub GetLearnSentences_Click(sender As Object, e As EventArgs)
        RichViewScreen.Clear()

        If learnedSentencesCache.Count > 0 Then
            AppendAndScroll("Learned Sentences:" & vbCrLf)
            For Each sentence In learnedSentencesCache
                AppendAndScroll(sentence & vbCrLf)
            Next
        Else
            AppendAndScroll("No sentences learned yet." & vbCrLf)
        End If
        ' Show learned question/response pairs
        If File.Exists(learnedPairsFile) Then
            Dim lines = File.ReadAllLines(learnedPairsFile)
            If lines.Length > 0 Then
                AppendAndScroll(vbCrLf & "Learned Question/Response Pairs:" & vbCrLf)
                For Each line In lines
                    Dim parts = line.Split("|"c)
                    If parts.Length = 2 Then
                        AppendAndScroll("Q: " & parts(0).Trim & vbCrLf & "A: " & parts(1).Trim & vbCrLf)
                    End If
                Next
            End If
        End If
    End Sub

    ' Returns the closest word from the knownWords list to the input word, or the original word if no close match is found
    Private Function CorrectSpelling(word As String, knownWords As List(Of String)) As String
        Dim minDist As Integer = Integer.MaxValue
        Dim bestMatch As String = word
        For Each w In knownWords
            Dim dist = LevenshteinDistance(word.ToLower(), w.ToLower())
            If dist < minDist AndAlso dist <= 2 Then ' Allow up to 2 edits for a correction
                minDist = dist
                bestMatch = w
            End If
        Next
        Return bestMatch
    End Function





    ' Correction logic: call this from your ButtonCorrectSentence_Click
    Private Sub ButtonCorrectSentence_Click(sender As Object, e As EventArgs) Handles ButtonCorrectSentence.Click
        Dim correction = TextBoxSend.Text.Trim()
        Dim sanitizedCorrection = SanitizeInput(correction)
        If String.IsNullOrEmpty(sanitizedCorrection) OrElse String.IsNullOrEmpty(lastGeneratedSentence) Then
            AppendAndScroll("No generated sentence to correct or correction is empty." & vbCrLf)
            UpdateStatus("No correction entered or no generated sentence to correct.")
            Return
        End If
        File.AppendAllText(learnedFile, sanitizedCorrection & vbCrLf)
        File.AppendAllText(minedFile, "[CORRECTED] " & sanitizedCorrection & vbCrLf)
        File.AppendAllText(minedFile, $"[CORRECTION] {SanitizeInput(lastGeneratedSentence)}|{sanitizedCorrection}" & vbCrLf)
        AppendAndScroll($"Correction learned: '{sanitizedCorrection}' for generated: '{lastGeneratedSentence}'" & vbCrLf)
        lastCorrectedSentence = sanitizedCorrection
        lastGeneratedSentence = Nothing
        AppendAndScroll("Now enter a response for the corrected sentence and press Send." & vbCrLf)
        UpdateStatus($"Learned correction: {sanitizedCorrection}")
        TextBoxSend.Clear()
    End Sub

    ' Add this function inside your Form1 class (but outside any other method)
    Private Function LevenshteinDistance(s As String, t As String) As Integer
        Dim n = s.Length
        Dim m = t.Length
        Dim d(n + 1, m + 1) As Integer

        If n = 0 Then Return m
        If m = 0 Then Return n

        For i = 0 To n
            d(i, 0) = i
        Next
        For j = 0 To m
            d(0, j) = j
        Next

        For i = 1 To n
            For j = 1 To m
                Dim cost = If(s(i - 1) = t(j - 1), 0, 1)
                d(i, j) = Math.Min(Math.Min(d(i - 1, j) + 1, d(i, j - 1) + 1), d(i - 1, j - 1) + cost)
            Next
        Next

        Return d(n, m)
    End Function





    Private Sub CopyToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CopyToolStripMenuItem.Click
        RichViewScreen.Copy()
    End Sub



    ' --- MULTI-USER LOAD FEATURE ---
    Private Sub SelectUser()
        Dim userList As New List(Of String)
        If File.Exists(userNameFile) Then
            userList.AddRange(File.ReadAllLines(userNameFile).Where(Function(u) Not String.IsNullOrWhiteSpace(u)))
        End If
        ' Auto-split single line with multiple words into separate users
        If userList.Count = 1 AndAlso userList(0).Trim().Contains(" ") Then
            Dim splitUsers = userList(0).Split({" "c, ","c, ";"c, "|"c, "/"c, ControlChars.Tab}, StringSplitOptions.RemoveEmptyEntries).Select(Function(u) u.Trim()).Where(Function(u) u <> "").ToList()
            If splitUsers.Count > 1 Then
                userList = splitUsers
                File.WriteAllLines(userNameFile, userList)
            End If
        End If
        If userList.Count = 0 Then
            userName = InputBox("What is your name?", "User Name")
            userName = SanitizeInput(userName)
            If String.IsNullOrWhiteSpace(userName) Then
                userName = "User"
            End If
            File.WriteAllText(userNameFile, userName)
        ElseIf userList.Count = 1 Then
            userName = userList(0)
        Else
            ' Prompt user to select from list, repeat until valid or cancel
            Dim selIdx As Integer = -1
            Do
                Dim prompt As String = "Select your user number:" & vbCrLf
                For i = 0 To userList.Count - 1
                    prompt &= $"{i + 1}. {userList(i)}" & vbCrLf
                Next
                prompt &= $"(Total users: {userList.Count})"
                Dim sel As String = InputBox(prompt, "Select User")
                If String.IsNullOrEmpty(sel) Then
                    ' User clicked Cancel or closed dialog
                    userName = Nothing
                    Application.Exit()
                    Return
                End If
                If Integer.TryParse(sel, selIdx) AndAlso selIdx >= 1 AndAlso selIdx <= userList.Count Then
                    userName = userList(selIdx - 1)
                Else
                    userName = Nothing
                End If
            Loop While String.IsNullOrEmpty(userName)
        End If
        AppendAndScroll($"Hello, {userName}! Welcome back." & vbCrLf)
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SelectUser()
        ReloadLearnedWords()
        ReloadLearnedSentences()
        LoadSynonymDictionary()
        InitFileWatchers() ' Start file watchers for cache reload
    End Sub

    ' --- FILE WATCHERS ---
    Private learnedWordsWatcher As FileSystemWatcher
    Private learnedSentencesWatcher As FileSystemWatcher

    Private Sub InitFileWatchers()
        ' Watch for changes to learnedWordsFile
        learnedWordsWatcher = New FileSystemWatcher()
        learnedWordsWatcher.Path = Path.GetDirectoryName(Path.GetFullPath(learnedWordsFile))
        learnedWordsWatcher.Filter = Path.GetFileName(learnedWordsFile)
        learnedWordsWatcher.NotifyFilter = NotifyFilters.LastWrite Or NotifyFilters.Size Or NotifyFilters.FileName
        AddHandler learnedWordsWatcher.Changed, AddressOf OnLearnedWordsFileChanged
        AddHandler learnedWordsWatcher.Created, AddressOf OnLearnedWordsFileChanged
        AddHandler learnedWordsWatcher.Renamed, AddressOf OnLearnedWordsFileChanged
        AddHandler learnedWordsWatcher.Deleted, AddressOf OnLearnedWordsFileChanged
        learnedWordsWatcher.EnableRaisingEvents = True

        ' Watch for changes to learnedFile
        learnedSentencesWatcher = New FileSystemWatcher()
        learnedSentencesWatcher.Path = Path.GetDirectoryName(Path.GetFullPath(learnedFile))
        learnedSentencesWatcher.Filter = Path.GetFileName(learnedFile)
        learnedSentencesWatcher.NotifyFilter = NotifyFilters.LastWrite Or NotifyFilters.Size Or NotifyFilters.FileName
        AddHandler learnedSentencesWatcher.Changed, AddressOf OnLearnedSentencesFileChanged
        AddHandler learnedSentencesWatcher.Created, AddressOf OnLearnedSentencesFileChanged
        AddHandler learnedSentencesWatcher.Renamed, AddressOf OnLearnedSentencesFileChanged
        AddHandler learnedSentencesWatcher.Deleted, AddressOf OnLearnedSentencesFileChanged
        learnedSentencesWatcher.EnableRaisingEvents = True
    End Sub

    Private Sub OnLearnedWordsFileChanged(sender As Object, e As FileSystemEventArgs)
        ' Delay to avoid file lock issues
        Threading.Thread.Sleep(100)
        ReloadLearnedWords()
    End Sub

    Private Sub OnLearnedSentencesFileChanged(sender As Object, e As FileSystemEventArgs)
        Threading.Thread.Sleep(100)
        ReloadLearnedSentences()
    End Sub

    ' --- EMAIL DETECTION AND HANDLING ---
    Private Function HandleEmailDetection(input As String) As Boolean
        Dim emailPattern As String = "^[A-Za-z0-9._%+-]+@[A-ZaZ0-9.-]+\.[A-ZaZ]{2,}$"
        If Regex.IsMatch(input, emailPattern) Then
            Dim emailFile As String = "LearnedEmails.txt"
            Dim knownEmails As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            If File.Exists(emailFile) Then
                For Each line In File.ReadAllLines(emailFile)
                    knownEmails.Add(line.Trim())
                Next
            End If
            Dim sanitizedInput = SanitizeInput(input)
            If knownEmails.Contains(sanitizedInput) Then
                AppendAndScroll("AI: I remember that email!" & vbCrLf)
            Else
                AppendAndScroll("AI: Is that your email?" & vbCrLf)
                File.AppendAllText(emailFile, sanitizedInput & vbCrLf)
            End If
            File.AppendAllText(minedFile, "[EMAIL] " & sanitizedInput & vbCrLf)
            TextBoxSend.Clear()
            Return True
        End If
        Return False
    End Function

    ' --- TIME/DATE QUESTION HANDLING ---
    Private Function HandleTimeDateQuestions(input As String) As Boolean
        Dim lowerInput = input.ToLower()
        If lowerInput.Contains("time") Then
            Dim currentTime = DateTime.Now.ToString("hh:mm:ss tt")
            AppendAndScroll("AI answer: The current time is " & currentTime & vbCrLf)
            File.AppendAllText(minedFile, $"[ANSWER] The current time is {currentTime}" & vbCrLf)
            TextBoxSend.Clear()
            Return True
        ElseIf lowerInput.Contains("date") Then
            Dim currentDate = DateTime.Now.ToString("yyyy-MM-dd")
            AppendAndScroll("AI answer: Today's date is " & currentDate & vbCrLf)
            File.AppendAllText(minedFile, $"[ANSWER] Today's date is {currentDate}" & vbCrLf)
            TextBoxSend.Clear()
            Return True
        End If
        Return False
    End Function

    ' --- Helper: Find answer for chat input ---
    Private Function FindChatAnswer(input As String, ByRef matchInfo As String) As String
        ' Helper to clean and normalize sentences (lowercase, trim punctuation)
        Dim NormalizeSentence = Function(text As String) As String
                                    Dim chars = text.ToLower().Where(Function(ch) Char.IsLetterOrDigit(ch) Or Char.IsWhiteSpace(ch)).ToArray()
                                    Return New String(chars).Trim()
                                End Function

        Dim normalizedInput As String = NormalizeSentence(input)
        If File.Exists(learnedPairsFile) Then
            For Each line In File.ReadAllLines(learnedPairsFile)
                Dim parts = line.Split("|"c)
                If parts.Length = 2 Then
                    Dim question = parts(0).Trim()
                    Dim answerCandidate = parts(1).Trim()
                    If NormalizeSentence(question) = normalizedInput Then
                        matchInfo = $"Matched by exact sentence: '{question}'"
                        Return answerCandidate
                    End If
                End If
            Next
        End If
        matchInfo = "No match found."
        Return Nothing
    End Function

    ' --- Helper: Learn from unknowns ---
    Private Sub LearnFromUnknown(input As String)
        AppendAndScroll("AI does not know the answer yet." & vbCrLf)
        ' Learn from unknowns: prompt user to teach
        Dim teach = InputBox("What should the AI answer to: " & input, "Teach AI")
        Dim sanitizedTeach = SanitizeInput(teach)
        If Not String.IsNullOrWhiteSpace(sanitizedTeach) Then
            File.AppendAllText(learnedPairsFile, SanitizeInput(input.Trim()) & "|" & sanitizedTeach & vbCrLf)
            AppendAndScroll($"AI learned: '{input}' -> '{teach}'" & vbCrLf)
            UpdateStatus($"Learned new response: {sanitizedTeach}")
        Else
            UpdateStatus("No response entered for unknown input.")
        End If
    End Sub

    ' Helper to update the status label
    Private Sub UpdateStatus(msg As String)
        lblstatus.Text = msg
    End Sub



    ' --- LEARN SENTENCES CLICK HANDLER (for chat and button) ---
    Private Sub LearnSentences_Click(sender As Object, e As EventArgs)
        Dim sentence As String = TextBoxSend.Text.Trim()
        Dim sanitizedSentence = SanitizeInput(sentence)
        If String.IsNullOrWhiteSpace(sanitizedSentence) Then
            AppendAndScroll("No sentence entered to learn." & vbCrLf)
            Return
        End If
        File.AppendAllText(learnedFile, sanitizedSentence & vbCrLf)
        File.AppendAllText(minedFile, "[SENTENCE] " & sanitizedSentence & vbCrLf)
        ReloadLearnedSentences()
        AppendAndScroll("Learned sentence: " & sanitizedSentence & vbCrLf)
        TextBoxSend.Clear()
    End Sub


    ' Helper to remix two sentences by swapping a random word


    ' Helper to classify word length
    Private Function WordType(word As String) As String
        If word.Length = 1 Then
            Return "single-letter"
        ElseIf word.Length = 2 Then
            Return "double-letter"
        ElseIf word.Length > 2 Then
            Return "longer"
        Else
            Return "empty"
        End If
    End Function


    ' --- DIARY FEATURE LOGIC ---
    Private Function EncryptDiaryText(plainText As String) As String
        ' Simple XOR encryption with Base64 encoding
        Dim key = diaryKey
        Dim inputBytes = System.Text.Encoding.UTF8.GetBytes(plainText)
        Dim keyBytes = System.Text.Encoding.UTF8.GetBytes(key)
        For i = 0 To inputBytes.Length - 1
            inputBytes(i) = inputBytes(i) Xor keyBytes(i Mod keyBytes.Length)
        Next
        Return Convert.ToBase64String(inputBytes)
    End Function
    Private Function DecryptDiaryText(cipherText As String) As String
        Try
            Dim key = diaryKey
            Dim inputBytes = Convert.FromBase64String(cipherText)
            Dim keyBytes = System.Text.Encoding.UTF8.GetBytes(key)
            For i = 0 To inputBytes.Length - 1
                inputBytes(i) = inputBytes(i) Xor keyBytes(i Mod keyBytes.Length)
            Next
            Return System.Text.Encoding.UTF8.GetString(inputBytes)
        Catch ex As Exception
            Return "[Decryption Error]"
        End Try
    End Function

    ' --- APPOINTMENT FEATURE ---
    Private Sub HandleAppointmentFeature(input As String)
        Dim appointmentFile As String = "Appointments.txt"
        Dim lowerInput = input.ToLower()
        If input.Equals("add appointment", StringComparison.OrdinalIgnoreCase) Then
            Dim apptName As String = InputBox("Enter the appointment name:", "Add Appointment").Trim()
            If String.IsNullOrWhiteSpace(apptName) Then
                AppendAndScroll("No appointment name entered. Appointment not added." & vbCrLf)
                Return
            End If
            Dim apptDate As String = ""
            Dim validDate As Boolean = False
            Do
                apptDate = InputBox("Enter the appointment date (YYYY-MM-DD, today, or tomorrow):", "Add Appointment").Trim()
                If String.IsNullOrWhiteSpace(apptDate) Then
                    AppendAndScroll("No appointment date entered. Appointment not added." & vbCrLf)
                    Return
                End If
                If apptDate.Equals("today", StringComparison.OrdinalIgnoreCase) Then
                    apptDate = DateTime.Now.ToString("yyyy-MM-dd")
                    validDate = True
                ElseIf apptDate.Equals("tomorrow", StringComparison.OrdinalIgnoreCase) Then
                    apptDate = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd")
                    validDate = True
                Else
                    Dim dt As DateTime
                    If DateTime.TryParse(apptDate, dt) Then
                        apptDate = dt.ToString("yyyy-MM-dd")
                        validDate = True
                    Else
                        MessageBox.Show("Invalid date format. Please enter YYYY-MM-DD, today, or tomorrow.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            Loop Until validDate
            ' Prompt for time
            Dim apptTime As String = ""
            Dim validTime As Boolean = False
            Do
                Dim defaultTime As String = DateTime.Now.ToString("h:mm tt") ' e.g., 2:30 PM
                apptTime = InputBox("Enter the appointment time (e.g., 2:30 PM):", "Add Appointment", defaultTime).Trim()
                If String.IsNullOrWhiteSpace(apptTime) Then
                    AppendAndScroll("No appointment time entered. Appointment not added." & vbCrLf)
                    Return
                End If
                Dim t As DateTime
                If DateTime.TryParse(apptTime, t) Then
                    apptTime = t.ToString("h:mm tt") ' Always store as 12-hour with AM/PM
                    validTime = True
                Else
                    MessageBox.Show("Invalid time format. Please enter a time like 2:30 PM.", "Invalid Time", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            Loop Until validTime
            File.AppendAllText(appointmentFile, apptName & "|" & apptDate & "|" & apptTime & vbCrLf)
            AppendAndScroll($"Appointment added: {apptName} on {apptDate} at {apptTime}" & vbCrLf)
            Return
        ElseIf input.Equals("check appointment", StringComparison.OrdinalIgnoreCase) _
            OrElse input.Equals("list appointment feature", StringComparison.OrdinalIgnoreCase) _
            OrElse lowerInput = "list appointment" Then
            RichViewScreen.Clear()
            If File.Exists(appointmentFile) Then
                Dim lines = File.ReadAllLines(appointmentFile)
                If lines.Length > 0 Then
                    AppendAndScroll("Appointments:" & vbCrLf)
                    For Each line In lines
                        Dim parts = line.Split("|"c)
                        If parts.Length = 3 Then
                            AppendAndScroll($"- {parts(0).Trim()} on {parts(1).Trim()} at {parts(2).Trim()}" & vbCrLf)
                        ElseIf parts.Length = 2 Then
                            AppendAndScroll($"- {parts(0).Trim()} on {parts(1).Trim()}" & vbCrLf)
                        End If
                    Next
                Else
                    AppendAndScroll("No appointments found." & vbCrLf)
                End If
            Else
                AppendAndScroll("No appointments found." & vbCrLf)
            End If
            Return
        ElseIf lowerInput.StartsWith("delete appointment ") Then
            Dim apptNameToDelete As String = input.Substring("delete appointment ".Length).Trim()
            If String.IsNullOrWhiteSpace(apptNameToDelete) Then
                AppendAndScroll("No appointment name specified to delete." & vbCrLf)
                Return
            End If
            If Not File.Exists(appointmentFile) Then
                AppendAndScroll("No appointments found to delete." & vbCrLf)
                Return
            End If
            Dim lines = File.ReadAllLines(appointmentFile)
            Dim remaining = New List(Of String)()
            Dim deletedCount As Integer = 0
            For Each line In lines
                Dim parts = line.Split("|"c)
                If parts.Length >= 1 AndAlso Not parts(0).Trim().Equals(apptNameToDelete, StringComparison.OrdinalIgnoreCase) Then
                    remaining.Add(line)
                ElseIf parts.Length >= 1 AndAlso parts(0).Trim().Equals(apptNameToDelete, StringComparison.OrdinalIgnoreCase) Then
                    deletedCount += 1
                End If
            Next
            File.WriteAllLines(appointmentFile, remaining)
            If deletedCount > 0 Then
                AppendAndScroll($"Deleted {deletedCount} appointment(s) named '{apptNameToDelete}'." & vbCrLf)
            Else
                AppendAndScroll($"No appointment found with the name '{apptNameToDelete}'." & vbCrLf)
            End If
            Return
        End If
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        RichViewScreen.Clear()
        If learnedWordsCache.Count > 0 Then
            For Each word In learnedWordsCache
                AppendAndScroll(word & vbCrLf)
            Next
        Else
            AppendAndScroll("No words learned yet." & vbCrLf)
        End If
    End Sub

    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        RichViewScreen.Clear()
        If learnedSentencesCache.Count > 0 Then
            AppendAndScroll("Learned Sentences:" & vbCrLf)
            For Each sentence In learnedSentencesCache
                AppendAndScroll(sentence & vbCrLf)
            Next
        Else
            AppendAndScroll("No sentences learned yet." & vbCrLf)
        End If
        ' Show learned question/response pairs
        If File.Exists(learnedPairsFile) Then
            Dim lines = File.ReadAllLines(learnedPairsFile)
            If lines.Length > 0 Then
                AppendAndScroll(vbCrLf & "Learned Question/Response Pairs:" & vbCrLf)
                For Each line In lines
                    Dim parts = line.Split("|"c)
                    If parts.Length = 2 Then
                        AppendAndScroll("Q: " & parts(0).Trim() & vbCrLf & "A: " & parts(1).Trim() & vbCrLf)
                    End If
                Next
            End If
        End If
    End Sub

    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles ToolStripButton3.Click
        Dim wordFreqFile As String = "WordFrequency.txt"
        If Not File.Exists(wordFreqFile) Then
            AppendAndScroll("No word frequency data yet." & vbCrLf)
            Return
        End If
        Dim freqList = New List(Of Tuple(Of String, Integer))()
        For Each line In File.ReadAllLines(wordFreqFile)
            Dim parts = line.Split("|"c)
            If parts.Length = 2 Then
                Dim w = parts(0).Trim()
                Dim cnt As Integer
                If Integer.TryParse(parts(1).Trim(), cnt) Then
                    freqList.Add(Tuple.Create(w, cnt))
                End If
            End If
        Next
        freqList = freqList.OrderByDescending(Function(t) t.Item2).ToList()
        AppendAndScroll("Word Frequency:" & vbCrLf)
        For Each t In freqList
            AppendAndScroll($"{t.Item1}: {t.Item2}" & vbCrLf)
        Next
    End Sub

    Private Sub ToolStripButton4_Click(sender As Object, e As EventArgs) Handles ToolStripButton4.Click
        Dim newWords As String = InputBox("Enter a new word or a group of synonyms separated by commas (e.g., happy, joyful, glad):", "Learn New Word").Trim()
        If String.IsNullOrEmpty(newWords) Then Return

        ' Save the group as a new line
        File.AppendAllText(learnedWordsFile, newWords & vbCrLf)
        ReloadLearnedWords()
        LoadSynonymDictionary()
        AppendAndScroll("Learned word group: " & newWords & vbCrLf)
        File.AppendAllText(minedFile, "[WORD GROUP] " & newWords & vbCrLf)
        UpdateStatus("Learned new word group: " & newWords)
    End Sub

    Private Sub ToolStripButton5_Click(sender As Object, e As EventArgs) Handles ToolStripButton5.Click
        Dim newWords As String = InputBox("Enter a new word (e.g., speedy):", "Add").Trim()
        If String.IsNullOrEmpty(newWords) Then Return

        ' Save the group as a new line
        File.AppendAllText(learnedWordsFile, newWords & vbCrLf)
        ReloadLearnedWords()
        LoadSynonymDictionary()
        AppendAndScroll("Added word group: " & newWords & vbCrLf)
        File.AppendAllText(minedFile, "[WORD GROUP] " & newWords & vbCrLf)
        UpdateStatus("Added new word group: " & newWords)
    End Sub

    Private Sub ToolStripButton6_Click(sender As Object, e As EventArgs) Handles ToolStripButton6.Click
        ReloadLearnedWords()
        ReloadLearnedSentences()

        If Not File.Exists(minedFile) Then
            AppendAndScroll("AI has nothing to say yet. (No mined file found)" & vbCrLf)
            Return
        End If

        ' Gather all sentences the AI knows
        Dim lines = File.ReadAllLines(minedFile)
        Dim sentences = New List(Of String)

        For Each l In lines
            If String.IsNullOrWhiteSpace(l) Then Continue For
            If l.StartsWith("[SENTENCE]") OrElse l.StartsWith("[CORRECTED]") OrElse l.StartsWith("[GENERATED]") Then
                sentences.Add(l.Substring(l.IndexOf("]") + 1).Trim)
            ElseIf l.StartsWith("[PAIR]") Then
                Dim pair = l.Substring(l.IndexOf("]") + 1).Trim.Split("|"c)
                If pair.Length = 2 Then
                    sentences.Add(pair(0).Trim)
                    sentences.Add(pair(1).Trim)
                End If
            End If
        Next

        ' Also add sentences from learnedSentencesCache
        sentences.AddRange(learnedSentencesCache)

        If sentences.Count < 2 Then
            AppendAndScroll("AI has nothing to say yet. (Not enough learned sentences)" & vbCrLf)
            Return
        End If

        ' Build a simple Markov chain (bigram model)
        Dim rnd As New Random
        Dim markov = New Dictionary(Of String, List(Of String))
        For Each s In sentences
            Dim words = s.Split({" "c}, StringSplitOptions.RemoveEmptyEntries)
            For i = 0 To words.Length - 2
                Dim key = words(i)
                Dim nextWord = words(i + 1)
                If Not markov.ContainsKey(key) Then
                    markov(key) = New List(Of String)
                End If
                markov(key).Add(nextWord)
            Next
        Next

        ' Pick a random starting word
        Dim allWords = markov.Keys.ToList
        If allWords.Count = 0 Then
            AppendAndScroll("AI has nothing to say yet. (No bigrams found)" & vbCrLf)
            Return
        End If
        ' Set min/max sentence length
        Dim minLen As Integer = 4
        Dim maxLen As Integer = 10
        Dim sentenceLength = rnd.Next(minLen, Math.Min(maxLen, allWords.Count) + 1)
        Dim currentWord = allWords(rnd.Next(allWords.Count))
        Dim generatedWords = New List(Of String) From {currentWord}
        Dim usedWords As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {currentWord}

        ' Generate a sentence up to maxLen words, avoid repeating words
        For i = 1 To sentenceLength - 1
            If markov.ContainsKey(currentWord) AndAlso markov(currentWord).Count > 0 Then
                ' Filter out already used words for more variety
                Dim possibleNext = markov(currentWord).Where(Function(w) Not usedWords.Contains(w)).ToList
                Dim nextWord As String
                If possibleNext.Count > 0 Then
                    nextWord = possibleNext(rnd.Next(possibleNext.Count))
                Else
                    ' If all next words are used, allow repeats
                    nextWord = markov(currentWord)(rnd.Next(markov(currentWord).Count))
                End If
                generatedWords.Add(nextWord)
                usedWords.Add(nextWord)
                currentWord = nextWord
            Else
                Exit For
            End If
        Next

        ' Use synonyms for variety
        For i = 0 To generatedWords.Count - 1
            Dim word = generatedWords(i)
            If synonymDict.ContainsKey(word) AndAlso synonymDict(word).Count > 0 AndAlso rnd.NextDouble() < 0.5 Then
                ' 50% chance to swap with a synonym
                Dim synList = synonymDict(word)
                generatedWords(i) = synList(rnd.Next(synList.Count))
            End If
        Next

        ' Spell correction using learned words
        Dim knownWords As New List(Of String)(learnedWordsCache)
        Dim correctedWords = generatedWords.Select(Function(w) CorrectSpelling(w, knownWords)).ToList()
        Dim generatedSentence = String.Join(" ", correctedWords) & "."
        AppendAndScroll("AI says: " & generatedSentence & vbCrLf)
        File.AppendAllText(minedFile, "[GENERATED] " & generatedSentence & vbCrLf)
        lastGeneratedSentence = generatedSentence
    End Sub

    Private Sub ToolStripButton8_Click_1(sender As Object, e As EventArgs) Handles ToolStripButton8.Click
        ReloadLearnedWords()
        RichViewScreen.Clear()

        If learnedWordsCache.Count = 0 Then
            AppendAndScroll("No words learned yet to generate a sentence." & vbCrLf)
            lastGeneratedSentence = Nothing
            Return
        End If
        Dim words = learnedWordsCache.ToList()
        Dim rnd As New Random()
        ' Set min/max sentence length
        Dim minLen As Integer = 4
        Dim maxLen As Integer = 10
        Dim sentenceLength = rnd.Next(minLen, Math.Min(maxLen, words.Count) + 1)
        Dim chosenWords As New List(Of String)()
        Dim usedWords As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        ' Pick a random starting word
        Dim firstWord = words(rnd.Next(words.Count))
        chosenWords.Add(firstWord)
        usedWords.Add(firstWord)
        For i = 1 To sentenceLength - 1
            Dim availableWords = words.Where(Function(w) Not usedWords.Contains(w)).ToList()
            Dim idx As Integer
            If availableWords.Count > 0 Then
                idx = rnd.Next(availableWords.Count)
                chosenWords.Add(availableWords(idx))
                usedWords.Add(availableWords(idx))
            Else
                ' If all words used, allow repeats
                idx = rnd.Next(words.Count)
                chosenWords.Add(words(idx))
            End If
        Next
        ' Use synonyms for variety
        For i = 0 To chosenWords.Count - 1
            Dim word = chosenWords(i)
            If synonymDict.ContainsKey(word) AndAlso synonymDict(word).Count > 0 AndAlso rnd.NextDouble() < 0.5 Then
                ' 50% chance to swap with a synonym
                Dim synList = synonymDict(word)
                chosenWords(i) = synList(rnd.Next(synList.Count))
            End If
        Next
        ' Spell correction using learned words
        Dim knownWords As New List(Of String)(learnedWordsCache)
        Dim correctedWords = chosenWords.Select(Function(w) CorrectSpelling(w, knownWords)).ToList()
        Dim generatedSentence = String.Join(" ", correctedWords) & "."
        lastGeneratedSentence = generatedSentence
        AppendAndScroll("AI generated: " & generatedSentence & vbCrLf)
        File.AppendAllText(minedFile, "[GENERATED] " & generatedSentence & vbCrLf)
        ' If the generated sentence is a question, set as pending question
        If generatedSentence.Trim().EndsWith("?") Then
            File.WriteAllText(pendingFile, generatedSentence)
            AppendAndScroll("Waiting for a response to the AI's question..." & vbCrLf)
        End If
    End Sub

    Private Sub ToolStripButton9_Click(sender As Object, e As EventArgs) Handles ToolStripButton9.Click
        If String.IsNullOrEmpty(lastGeneratedSentence) Then
            AppendAndScroll("No generated sentence to correct." & vbCrLf)
            Return
        End If
        Dim correction = InputBox("What is the correct sentence?", "Correct AI Sentence")
        Dim sanitizedCorrection = SanitizeInput(correction)
        If String.IsNullOrWhiteSpace(sanitizedCorrection) Then
            AppendAndScroll("No correction entered." & vbCrLf)
            Return
        End If
        File.AppendAllText(learnedFile, sanitizedCorrection & vbCrLf)
        File.AppendAllText(minedFile, "[CORRECTED] " & sanitizedCorrection & vbCrLf)
        File.AppendAllText(minedFile, $"[CORRECTION] {SanitizeInput(lastGeneratedSentence)}|{sanitizedCorrection}" & vbCrLf)
        AppendAndScroll($"Correction learned: '{sanitizedCorrection}' for generated: '{lastGeneratedSentence}'" & vbCrLf)
        lastCorrectedSentence = sanitizedCorrection
        lastGeneratedSentence = Nothing
        AppendAndScroll("Now enter a response for the corrected sentence and press Send." & vbCrLf)
    End Sub

    Private Sub ToolStripButton10_Click(sender As Object, e As EventArgs) Handles ToolStripButton10.Click
        ReloadLearnedSentences()
        RichViewScreen.Clear()
        If learnedSentencesCache.Count > 0 Then
            Dim rnd As New Random()
            Dim idx As Integer = rnd.Next(learnedSentencesCache.Count)
            Dim sentence As String = learnedSentencesCache(idx)
            AppendAndScroll("Learned sentence: " & sentence & vbCrLf)
        Else
            AppendAndScroll("No sentences learned yet." & vbCrLf)
        End If
    End Sub

    Private Sub ToolStripButton11_Click(sender As Object, e As EventArgs) Handles ToolStripButton11.Click
        RichViewScreen.Clear()
        lblstatus.Text = "Status: Ready"
        AppendAndScroll($"Hello, {userName}!" & vbCrLf)
    End Sub

    Private Sub TextBoxSend_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBoxSend.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True ' Prevent ding sound and newline
            ButtonSend.PerformClick()
        ElseIf e.KeyCode = Keys.Up Then
            ' Navigate up in chat history
            If chatHistory.Count > 0 Then
                If chatHistoryIndex > 0 Then
                    chatHistoryIndex -= 1
                Else
                    chatHistoryIndex = 0
                End If
                TextBoxSend.Text = chatHistory(chatHistoryIndex)
                TextBoxSend.SelectionStart = TextBoxSend.Text.Length
            End If
            e.SuppressKeyPress = True
        ElseIf e.KeyCode = Keys.Down Then
            ' Navigate down in chat history
            If chatHistory.Count > 0 Then
                If chatHistoryIndex < chatHistory.Count - 1 Then
                    chatHistoryIndex += 1
                    TextBoxSend.Text = chatHistory(chatHistoryIndex)
                Else
                    chatHistoryIndex = chatHistory.Count
                    TextBoxSend.Text = ""
                End If
                TextBoxSend.SelectionStart = TextBoxSend.Text.Length
            End If
            e.SuppressKeyPress = True
        End If
    End Sub

    Private Sub Form1_MouseLeave(sender As Object, e As EventArgs) Handles Me.MouseLeave

    End Sub

    Private Sub Form1_MouseCaptureChanged(sender As Object, e As EventArgs) Handles Me.MouseCaptureChanged

    End Sub

    Private Sub ToolStripButton7_Click(sender As Object, e As EventArgs) Handles ToolStripButton7.Click
        ' Clear pending question file
        If File.Exists(pendingFile) Then
            File.WriteAllText(pendingFile, "")
        End If
        ' Clear any pending correction/response
        lastCorrectedSentence = Nothing
        ' Optionally clear the input box
        TextBoxSend.Clear()
        ' Notify user
        AppendAndScroll("Pending question and response cleared. You can start a new learning session." & vbCrLf)
    End Sub

    ' Load virus signatures from VirusSignatures.txt into cache
    Private Sub ReloadVirusSignatures()
        virusSignaturesCache.Clear()
        Dim sigFile As String = "VirusSignatures.txt"
        If File.Exists(sigFile) Then
            For Each line In File.ReadAllLines(sigFile)
                Dim sig = line.Trim()
                If Not String.IsNullOrWhiteSpace(sig) Then
                    virusSignaturesCache.Add(sig)
                End If
            Next
        End If
    End Sub

    ' --- ANTIVIRUS SCAN AND REMOVE ---
    Private Sub ToolStripButton12_Click(sender As Object, e As EventArgs) Handles ToolStripButton12.Click
        UpdateStatus("Antivirus: Scanning memory (up to 330 seconds)...")
        Application.DoEvents()

        Task.Run(Sub()
                     ' --- ADVANCED SIGNATURE LOADING ---
                     Dim sigFile As String = "VirusSignatures.txt"
                     Dim regexSignatures As New List(Of Regex)()
                     Dim hashSignatures As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                     If File.Exists(sigFile) Then
                         For Each line In File.ReadAllLines(sigFile)
                             Dim sig = line.Trim()
                             If String.IsNullOrWhiteSpace(sig) OrElse sig.StartsWith("#") Then Continue For
                             ' If signature looks like a hash (MD5/SHA1/SHA256), add to hash set
                             If System.Text.RegularExpressions.Regex.IsMatch(sig, "^[A-Fa-f0-9]{32,64}$") Then
                                 hashSignatures.Add(sig.ToLowerInvariant())
                             ElseIf sig.Contains("*") Then
                                 ' Convert wildcard to regex
                                 Dim pattern = "\\b" & System.Text.RegularExpressions.Regex.Escape(sig).Replace("\\*", ".*") & "\\b"
                                 regexSignatures.Add(New Regex(pattern, RegexOptions.IgnoreCase))
                             Else
                                 ' Whole word match
                                 regexSignatures.Add(New Regex("\\b" & System.Text.RegularExpressions.Regex.Escape(sig) & "\\b", RegexOptions.IgnoreCase))
                             End If
                         Next
                     End If

                     Threading.Thread.Sleep(1000) ' Simulate scan start delay

                     Dim scanDir As String = AppDomain.CurrentDomain.BaseDirectory
                     Dim txtFiles = Directory.GetFiles(scanDir, "*.txt", SearchOption.TopDirectoryOnly)
                     Dim foundThreats As New List(Of String)()
                     Dim removedThreats As New List(Of String)()
                     Dim quarantinedThreats As New List(Of String)()
                     Dim quarantineDir As String = Path.Combine(scanDir, "Quarantine")
                     If Not Directory.Exists(quarantineDir) Then Directory.CreateDirectory(quarantineDir)

                     For Each filePath In txtFiles
                         Dim lines = File.ReadAllLines(filePath).ToList()
                         Dim infectedLines As New List(Of Integer)()
                         For i = 0 To lines.Count - 1
                             Dim lineText = lines(i)
                             Dim lineHash = ""
                             If Not String.IsNullOrWhiteSpace(lineText) Then
                                 ' Compute MD5 hash of line
                                 Using md5 = System.Security.Cryptography.MD5.Create()
                                     Dim hashBytes = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(lineText))
                                     lineHash = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant()
                                 End Using
                                 If hashSignatures.Contains(lineHash) Then
                                     infectedLines.Add(i)
                                     foundThreats.Add($"{Path.GetFileName(filePath)}: [HASH] at line {i + 1}")
                                     Continue For
                                 End If
                             End If
                             ' Check regex signatures (wildcard and whole word)
                             For Each sigRegex In regexSignatures
                                 If sigRegex.IsMatch(lineText) Then
                                     infectedLines.Add(i)
                                     foundThreats.Add($"{Path.GetFileName(filePath)}: '{sigRegex.ToString()}' at line {i + 1}")
                                     Exit For
                                 End If
                             Next
                         Next
                         If infectedLines.Count > 0 Then
                             Try
                                 For j = infectedLines.Count - 1 To 0 Step -1
                                     lines.RemoveAt(infectedLines(j))
                                 Next
                                 File.WriteAllLines(filePath, lines)
                                 removedThreats.Add(Path.GetFileName(filePath))
                             Catch ex As Exception
                                 Dim dest = Path.Combine(quarantineDir, Path.GetFileName(filePath))
                                 Try
                                     File.Move(filePath, dest)
                                     quarantinedThreats.Add(Path.GetFileName(filePath))
                                 Catch
                                     quarantinedThreats.Add(Path.GetFileName(filePath) & " (failed to quarantine)")
                                 End Try
                             End Try
                         End If
                     Next

                     ' Update UI after scan (must use Invoke for UI thread)
                     Me.Invoke(Sub()
                                   RichViewScreen.Clear()
                                   If foundThreats.Count = 0 Then
                                       AppendAndScroll("Antivirus scan complete. No threats found." & vbCrLf)
                                   Else
                                       AppendAndScroll("Antivirus scan complete. Threats found:" & vbCrLf)
                                       For Each t In foundThreats
                                           AppendAndScroll("- " & t & vbCrLf)
                                       Next
                                       If removedThreats.Count > 0 Then
                                           AppendAndScroll(vbCrLf & "Removed threats from files:" & vbCrLf)
                                           For Each f In removedThreats.Distinct()
                                               AppendAndScroll("- " & f & vbCrLf)
                                           Next
                                       End If
                                       If quarantinedThreats.Count > 0 Then
                                           AppendAndScroll(vbCrLf & "Quarantined files (could not clean):" & vbCrLf)
                                           For Each f In quarantinedThreats.Distinct()
                                               AppendAndScroll("- " & f & vbCrLf)
                                           Next
                                       End If
                                   End If
                                   UpdateStatus("Antivirus: Scan complete.")
                               End Sub)
                 End Sub)
    End Sub

    Private Sub ToolStripButton13_Click(sender As Object, e As EventArgs) Handles ToolStripButton13.Click
        If String.IsNullOrEmpty(lastGeneratedSentence) Then
            AppendAndScroll("No generated sentence to confirm as correct." & vbCrLf)
            UpdateStatus("No generated sentence to confirm.")
            Return
        End If
        AppendAndScroll($"AI made a correct sentence: '{lastGeneratedSentence}'" & vbCrLf)
        UpdateStatus($"Correct sentence confirmed: {lastGeneratedSentence}")
        ' Prompt for a response
        Dim response = InputBox("Please enter a response for: " & lastGeneratedSentence, "Add Response to AI Sentence")
        Dim sanitizedResponse = SanitizeInput(response)
        If Not String.IsNullOrWhiteSpace(sanitizedResponse) Then
            File.AppendAllText(learnedPairsFile, SanitizeInput(lastGeneratedSentence) & "|" & sanitizedResponse & vbCrLf)
            AppendAndScroll($"Learned response: '{sanitizedResponse}' for sentence: '{lastGeneratedSentence}'" & vbCrLf)
            File.AppendAllText(minedFile, $"[PAIR] {SanitizeInput(lastGeneratedSentence)}|{sanitizedResponse}" & vbCrLf)
            UpdateStatus($"Learned response for generated sentence: {sanitizedResponse}")
        Else
            AppendAndScroll("No response entered for the sentence." & vbCrLf)
            UpdateStatus("No response entered for generated sentence.")
        End If
        lastGeneratedSentence = Nothing
        TextBoxSend.Clear()
    End Sub

    Private Sub ToolStripButton14_Click(sender As Object, e As EventArgs) Handles ToolStripButton14.Click
        AboutBox1.Show()
    End Sub

    Private Sub ToolStripButton15_Click(sender As Object, e As EventArgs) Handles ToolStripButton15.Click
        Dim helpDlg As New HelpDialog()
        helpDlg.ShowDialog(Me)
    End Sub
End Class
