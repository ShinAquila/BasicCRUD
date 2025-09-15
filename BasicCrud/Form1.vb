Imports MySql.Data.MySqlClient

Public Class Form1
    ' Define the connection string as a class-level variable
    Private connectionString As String = "server=localhost;user id=root;password=;database=db_record"

    ' Test Connection Button
    Private Sub btnTestConnection_Click(sender As Object, e As EventArgs) Handles btnTestConnection.Click
        Dim connection As New MySqlConnection(connectionString)

        Try
            ' Open the connection
            connection.Open()
            ' Update the status label
            lblConnectionStatus.Text = "Connected"
            lblConnectionStatus.ForeColor = Color.Green
        Catch ex As MySqlException
            ' Display the error message
            lblConnectionStatus.Text = "Error: " & ex.Message
            lblConnectionStatus.ForeColor = Color.Red
        Finally
            ' Close the connection if it was opened
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Sub

    ' Create
    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        ' Check if First Name or Last Name is blank
        If String.IsNullOrWhiteSpace(txtFirstName.Text) OrElse String.IsNullOrWhiteSpace(txtLastName.Text) Then
            MessageBox.Show("First Name and Last Name cannot be blank.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return ' Exit the method if validation fails
        End If

        ' Define the query
        Dim query = "INSERT INTO names (fname, lname) VALUES (@fname, @lname)"

        ' Create a connection and command
        Using connection As New MySqlConnection(connectionString)
            Using command As New MySqlCommand(query, connection)
                ' Add parameters to prevent SQL injection
                command.Parameters.AddWithValue("@fname", txtFirstName.Text)
                command.Parameters.AddWithValue("@lname", txtLastName.Text)

                Try
                    ' Open the connection and execute the query
                    connection.Open()
                    command.ExecuteNonQuery()
                    MessageBox.Show("Record created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ' Refresh the DataGridView after creating a record
                    RetrieveData()
                Catch ex As MySqlException
                    MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    'Retrieve
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RetrieveData()
    End Sub

    Private Sub RetrieveData()
        ' Define the query
        Dim query As String = "SELECT id, fname, lname FROM names"

        ' Create a connection and data adapter
        Using connection As New MySqlConnection(connectionString)
            Using adapter As New MySqlDataAdapter(query, connection)
                ' Create a DataTable to hold the results
                Dim table As New DataTable()

                Try
                    ' Fill the DataTable with data from the database
                    adapter.Fill(table)

                    ' Bind the DataTable to the DataGridView
                    dgvNames.DataSource = table

                    ' Optional: Adjust column headers for better readability
                    dgvNames.Columns("id").HeaderText = "ID"
                    dgvNames.Columns("fname").HeaderText = "First Name"
                    dgvNames.Columns("lname").HeaderText = "Last Name"
                Catch ex As MySqlException
                    MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    ' Auto-fill
    Private Sub dgvNames_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvNames.CellClick
        ' Ensure the click is on a valid row (not the header)
        If e.RowIndex >= 0 Then
            ' Get the selected row
            Dim selectedRow As DataGridViewRow = dgvNames.Rows(e.RowIndex)

            ' Populate the labels and textboxes with the selected row's data
            lblID.Text = selectedRow.Cells("id").Value.ToString()
            txtUpdateFirstName.Text = selectedRow.Cells("fname").Value.ToString()
            txtUpdateLastName.Text = selectedRow.Cells("lname").Value.ToString()

            ' Populate the delete labels
            lblDeleteID.Text = selectedRow.Cells("id").Value.ToString()
            lblDeleteFirstName.Text = selectedRow.Cells("fname").Value.ToString()
            lblDeleteLastName.Text = selectedRow.Cells("lname").Value.ToString()
        End If
    End Sub

    'Update proper
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        ' Check if an ID is selected
        If String.IsNullOrWhiteSpace(lblID.Text) Then
            MessageBox.Show("Please select a record to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Check if First Name or Last Name is blank
        If String.IsNullOrWhiteSpace(txtUpdateFirstName.Text) OrElse String.IsNullOrWhiteSpace(txtUpdateLastName.Text) Then
            MessageBox.Show("First Name and Last Name cannot be blank.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Define the query
        Dim query = "UPDATE names SET fname = @fname, lname = @lname WHERE id = @id"

        ' Create a connection and command
        Using connection As New MySqlConnection(connectionString)
            Using command As New MySqlCommand(query, connection)
                ' Add parameters to prevent SQL injection
                command.Parameters.AddWithValue("@fname", txtUpdateFirstName.Text)
                command.Parameters.AddWithValue("@lname", txtUpdateLastName.Text)
                command.Parameters.AddWithValue("@id", lblID.Text)

                Try
                    ' Open the connection and execute the query
                    connection.Open
                    command.ExecuteNonQuery
                    MessageBox.Show("Record updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                    ' Refresh the DataGridView to show the updated data
                    RetrieveData
                Catch ex As MySqlException
                    MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        ' Check if an ID is selected
        If String.IsNullOrWhiteSpace(lblDeleteID.Text) Then
            MessageBox.Show("Please select a record to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Confirm deletion with the user
        Dim confirmDelete As DialogResult = MessageBox.Show(
        $"Are you sure you want to delete the record for {lblDeleteFirstName.Text} {lblDeleteLastName.Text}?",
        "Confirm Delete",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning
    )

        If confirmDelete = DialogResult.Yes Then
            ' Define the query
            Dim query As String = "DELETE FROM names WHERE id = @id"

            ' Create a connection and command
            Using connection As New MySqlConnection(connectionString)
                Using command As New MySqlCommand(query, connection)
                    ' Add parameters to prevent SQL injection
                    command.Parameters.AddWithValue("@id", lblDeleteID.Text)

                    Try
                        ' Open the connection and execute the query
                        connection.Open()
                        command.ExecuteNonQuery()
                        MessageBox.Show("Record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ' Refresh the DataGridView to show the updated data
                        RetrieveData()

                        ' Clear the delete labels
                        lblDeleteID.Text = ""
                        lblDeleteFirstName.Text = ""
                        lblDeleteLastName.Text = ""
                    Catch ex As MySqlException
                        MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using
            End Using
        End If
    End Sub

End Class