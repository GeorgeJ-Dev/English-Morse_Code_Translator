Imports System
Imports System.Runtime.InteropServices
Imports System.Threading

Module Program
    Sub Main()

        Console.WriteLine("Please write any word to be converted into morese code or vice versa")

        Dim InPut As String = Console.ReadLine
        Dim count As Integer = 0

        Dim IsInPutMorseCode As Boolean = False
        Dim IsInPutLetters As Boolean = False

        Do Until (IsInPutMorseCode = True And IsInPutLetters = False) Or (IsInPutMorseCode = False And IsInPutLetters = True)

            Do Until count = InPut.Count

                If InPut(count) = "-" Or InPut(count) = "." Or InPut(count) = " " Then
                    IsInPutMorseCode = True
                Else
                    IsInPutLetters = True
                End If

                count += 1
            Loop

            If Not (IsInPutMorseCode = True And IsInPutLetters = False) And Not (IsInPutMorseCode = False And IsInPutLetters = True) Then
                Console.WriteLine("Input is invalid please enter another word")
            End If

        Loop

        If IsInPutMorseCode = True Then
            Console.WriteLine(DecodeMorse(InPut.ToUpper))
        ElseIf IsInPutLetters = True Then
            Console.WriteLine(EncodeMorse(InPut.ToUpper))
        End If

    End Sub

    Function EncodeMorse(Message As String) 'convert a message into morse code

        Dim OutPut As String = Nothing

        For Each Letter In Message

            Select Case Letter
                Case "A"
                    OutPut += (".-" & " ")
                Case "B"
                    OutPut += ("-..." & " ")
                Case "C"
                    OutPut += ("-.-." & " ")
                Case "D"
                    OutPut += ("-.." & " ")
                Case "E"
                    OutPut += ("." & " ")
                Case "F"
                    OutPut += ("..-." & " ")
                Case "G"
                    OutPut += ("--." & " ")
                Case "H"
                    OutPut += ("...." & " ")
                Case "I"
                    OutPut += (".." & " ")
                Case "J"
                    OutPut += (".---" & " ")
                Case "K"
                    OutPut += (".-." & " ")
                Case "L"
                    OutPut += (".-.." & " ")
                Case "M"
                    OutPut += ("--" & " ")
                Case "N"
                    OutPut += ("-." & " ")
                Case "O"
                    OutPut += ("---" & " ")
                Case "P"
                    OutPut += (".--." & " ")
                Case "Q"
                    OutPut += ("--.-" & " ")
                Case "R"
                    OutPut += (".-." & " ")
                Case "S"
                    OutPut += ("..." & " ")
                Case "T"
                    OutPut += ("-" & " ")
                Case "U"
                    OutPut += ("..-" & " ")
                Case "V"
                    OutPut += ("...-" & " ")
                Case "W"
                    OutPut += (".--" & " ")
                Case "X"
                    OutPut += ("-..-" & " ")
                Case "Y"
                    OutPut += ("-.--" & " ")
                Case "Z"
                    OutPut += ("--.." & " ")
            End Select
        Next

        Return OutPut


    End Function 'Space between each letter

    Function DecodeMorse(Message As String) 'convert morse code back into letters

        Dim OutPut As String = Nothing
        Dim count As Integer = 0
        Dim MorseLetter As String = Nothing

        Do Until count = Message.Count + 1

            If Not count = Message.Count AndAlso Not Message(count) = " " Then
                MorseLetter = (MorseLetter & Message(count))
            Else

                Select Case MorseLetter
                    Case ".-"
                        OutPut += ("A" & " ")
                    Case "-..."
                        OutPut += ("B" & " ")
                    Case "-.-."
                        OutPut += ("C" & " ")
                    Case "-.."
                        OutPut += ("D" & " ")
                    Case "."
                        OutPut += ("E" & " ")
                    Case "..-."
                        OutPut += ("F" & " ")
                    Case "--."
                        OutPut += ("G" & " ")
                    Case "...."
                        OutPut += ("H" & " ")
                    Case ".."
                        OutPut += ("I" & " ")
                    Case ".---"
                        OutPut += ("J" & " ")
                    Case "-.-"
                        OutPut += ("K" & " ")
                    Case ".-.."
                        OutPut += ("L" & " ")
                    Case "--"
                        OutPut += ("M" & " ")
                    Case "-."
                        OutPut += ("N" & " ")
                    Case "---"
                        OutPut += ("O" & " ")
                    Case ".--."
                        OutPut += ("P" & " ")
                    Case "--.-"
                        OutPut += ("Q" & " ")
                    Case ".-."
                        OutPut += ("R" & " ")
                    Case "..."
                        OutPut += ("S" & " ")
                    Case "-"
                        OutPut += ("T" & " ")
                    Case "..-"
                        OutPut += ("U" & " ")
                    Case "...-"
                        OutPut += ("V" & " ")
                    Case ".--"
                        OutPut += ("W" & " ")
                    Case "-..-"
                        OutPut += ("X" & " ")
                    Case "-.--"
                        OutPut += ("Y" & " ")
                    Case "--.."
                        OutPut += ("Z" & " ")
                End Select

                MorseLetter = Nothing

            End If

            count += 1

        Loop



        Return OutPut

    End Function
End Module
