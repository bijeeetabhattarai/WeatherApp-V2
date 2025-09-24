/*
Project 3
Bijita Bhattarai
Weather Analysis Version 3.0

This application allows user to enter weather data of the Mid west Region, It also calculates average Temperature of 
each state and the average Temperature of the region.
It allows user to edit, city search, remove one or multiple record or to remove all record at once
It allows user to search for highest and the lowest Temperature
It fetch data from Access DB during the load event, and addthe data to the access Db when user add information.
It shows the weather forecast message according to the temperature range

*/

using System.DirectoryServices.ActiveDirectory;
using System.Data.OleDb;
using System.Data;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System;
using System.Reflection;

namespace P2_Bhattarai_Bijitaa
{
    public partial class weatherForm : Form

    {
        // OleDbConnection object for database connection
        OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\Database2.accdb");
        //OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\is345sp24\Desktop\P3_Bhattarai_Bijita\P2_Bhattarai_Bijitaa\Database\Database2.accdb");
        public weatherForm()
        {
            InitializeComponent();
            //Initializing the text box event
            InitializeTextBoxEvents();
            // set the initial selected item to "Select-State"
            stateComboBox.SelectedIndex = 0;
            // Set up autocomplete suggestion and append mode for stateComboBox
            stateComboBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //sets the source to list of items in combo box
            stateComboBox.AutoCompleteSource = AutoCompleteSource.ListItems;
            //  the weatherPictureBox event handler to the form's Click event
            weatherPictureBox.Click += weatherPictureBox_Click_1;
            //set the date value to today's date
            dateTimePicker.Value = DateTime.Now;

        }

        // variable to store original background color
        private Color originalBackColor;

        //Method to initialize textbox events
        private void InitializeTextBoxEvents()
        {
            // loop through each controls in the form's controls
            foreach(Control control in Controls)
            {
                // check if the control is a textbox
                if (control is System.Windows.Forms.TextBox textBox)
                {
                    //associate textbox_enter method with the enter event
                    textBox.Enter += TextBox_Enter;
                    // associate textbox_leave method with leave event 
                    textBox.Leave += TextBox_Leave;
                }
            }
        }

        // method to trigger when textbox receive focus
        private void TextBox_Enter(object sender, EventArgs e)
        {
            //if sender is a textbox
            if (sender is System.Windows.Forms.TextBox textBox)
            {
                // Store the original back color
                originalBackColor = textBox.BackColor;
                // change background color to indicate focus
                textBox.BackColor = Color.LightPink;
            }
        }

        // method to triggered when textbox loses focus
        private void TextBox_Leave(object sender, EventArgs e)
        {
            if(sender is System.Windows.Forms.TextBox textBox)
            {
                // restore original background color of a textbox
              textBox.BackColor = originalBackColor;
            }
        }

        // method is triggered when key is pressed
        private void cityTxt_KeyDown(object sender, KeyEventArgs e)
        { 
            // if enter key is pressed
            if(e.KeyCode == Keys.Enter)
            {
                // set the focus to stateCombo box
                stateComboBox.Focus();
            }

        }

        //method triggered when a key is pressed
        private void stateComboBox_KeyDown(object sender, KeyEventArgs e)
        {
            // if enter key is pressed
            if (e.KeyCode == Keys.Enter)
            {
                //set focus to temp textbox
                tempTxt.Focus();
            }

        }
        // method is triggered when a key is pressed
        private void tempTxt_KeyDown(object sender, KeyEventArgs e)
        {
            // if enter key is pressed
            if (e.KeyCode == Keys.Enter)
            {
                //set the focus to dateTimePicker
                dateTimePicker.Focus();
            }

        }
        // method id triggered when a key is pressed
        private void dateTimePicker_KeyDown(object sender, KeyEventArgs e)
        {
            //if the enter key is pressed
            if (e.KeyCode == Keys.Enter)
            {
                // set focus to add button
               addButton.Focus();
            }

        }

      


        //beginning of input fields validators

        //validation for city name
        //method that takes 1 parameter and checks if it passes as city name. If not then throws exception else returns city name.
        public String validateCity(String city)
        {
            if (string.IsNullOrEmpty(city))
            {
                throw new Exception("City cannot be empty, Please enter the city name.");
            }
            else
            {
                return city;
            }
        }

        //validation for state name
        //method that takes 1 parameter and checks if it passes as state value. If not then throws exception else returns state value.
        public String validateState(String state)
        {
            if (string.IsNullOrEmpty(state) || state == "Select- State" || state.Any(char.IsDigit) || stateComboBox.SelectedIndex == -1)
            {
                throw new Exception("Plesae select or enter a valid state");
            }
            else
            {
                return state;
            }
        }

        //methos validation for temperature
        public double validateTemperature(String temp)
        {
            //parse the string to a double and return a boolean value depending on the conversion success or failure.
            //also returns the converted value if successful conversion, as 'out' in the double datatype.
            if (double.TryParse(tempTxt.Text, out double temperature))
            {
                // returns temperature if it is in the indicated range, else throws the exception with error.
                if (temperature >= -60 && temperature <= 130)
                {
                    return temperature;
                }
                else
                {
                    throw new Exception("Temperature must be between -60 and 130");
                }
            }
            //if conversion fails, meaning that there was no string present as input throws exception with error message.
            else
            {
                throw new Exception("Please enter a valid temperature");
            }
        }

        //method that validates for date
        //if the date field is null or empty throws exception else returns the selected date.
        public String validateDate(String date)
        {
            if (string.IsNullOrEmpty(date))
            {
                throw new Exception("Date must be selected.");
            }
            else
            {
                return date;
            }
        }

        //end of input field validators

      

        // variables declaration which will contain validated inputs for city, state, date and temperature
        string lineToAdd;
        string validatedCity;
        string validatedState;
        string validatedDate;
        double validatedTemp;

        // click event handler for add button
        private void addButton_Click(object sender, EventArgs e)
        {
    
            //sets validatedCity with cityTxt input if validateCity returns city name or else shows error message.
            try
            {
                validatedCity = validateCity(cityTxt.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //set the focus back
                cityTxt.Focus();
                return;
            }

            //sets validatedState with stateComboBox input if validateState returns a state or else shows error message.
            try
            {
                validatedState = validateState(stateComboBox.Text);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //set the focus back
                stateComboBox.Focus();
                return;
            }

            //sets validatedTemp with tempTxt input if validateTemperature returns a valid temp or else shows error message.
            try
            {
                validatedTemp = validateTemperature(tempTxt.Text);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //clear the textbox
                tempTxt.Clear();
                //set the focus
                tempTxt.Focus();
                // exit the method
                return;
            }

            try
            {
                validatedDate = validateDate(dateTimePicker.Value.ToString("MM-dd-yyyy"));
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //set the focus
                dateTimePicker.Focus();
                //exit the method
                return;
            }

            // save in to database using save method
            saveData(validatedDate, validatedCity, validatedState, validatedTemp);
            // clear the outputlistbox
            outputListBox.Items.Clear();
            // fatch the data again from db
            fetchData();



            // check if temp is less than or equal to 0
            if (validatedTemp <= 0)
            {
                // display the weather condition label
                weatherConditionLabel.Visible = true;
                //set the text to the weather condition label according to the temp range
                weatherConditionLabel.Text = "Freezing.\n Extreme Cold Alert:Stay warm indoors and limit outdoor ";
                // show the extremelt cold picture box and hide other picture box
                extremelyColdPictureBox.Visible = true;
                coldpictureBox.Visible = false;
                coolpictureBox.Visible = false;
                sunnyPictureBox.Visible = false;
                extremelyHotPictureBox.Visible = false;
            }
            // If the temperature is greater than 0 and less than or equal to 30
            else if (validatedTemp <= 30)
            {
                // display the weather condition label
                weatherConditionLabel.Visible = true;
                //set the text to the weather condition label according to the temp range
                weatherConditionLabel.Text = "Cold.\n Bundle up and Stay warm ";
                // show cold picture box and hide others
                coldpictureBox.Visible = true;
                coolpictureBox.Visible = false;
                sunnyPictureBox.Visible = false;
                extremelyHotPictureBox.Visible = false;
                extremelyColdPictureBox.Visible = false;

            }
            // If the temperature is greater than 30 and less than or equal to 50
            else if (validatedTemp <= 50)
            {
                // display the weather condition label
                weatherConditionLabel.Visible = true;
                //set the text to the weather condition label according to the temp range
                weatherConditionLabel.Text = "Cool.\n Wear a jacket to keep comfortable ";
                //show cool picture box and hide others 
                coolpictureBox.Visible = true;
                sunnyPictureBox.Visible = false;
                extremelyHotPictureBox.Visible = false;
                extremelyColdPictureBox.Visible = false;
                coldpictureBox.Visible = false;
            }
            // If the temperature is greater than 50 and less than or equal to 100
            else if (validatedTemp <= 100)
            {
                //display the weather condition label
                weatherConditionLabel.Visible = true;
                //set the text to the weather condition label according to the temp range
                weatherConditionLabel.Text = "Sunny.\n Stay hydrated and wear sunscreen ";
                // show sunny picture box and hide others
                sunnyPictureBox.Visible = true;
                extremelyColdPictureBox.Visible = false;
                coldpictureBox.Visible = false;
                coolpictureBox.Visible = false;
                extremelyHotPictureBox.Visible = false;
            }
            // If the temperature is greater than 100 and less than or equal to 130
            else if (validatedTemp <= 130 )
            {
                //display the weather condition label
                weatherConditionLabel.Visible = true;
                //set the text to the weather condition label according to the temp range
                weatherConditionLabel.Text = "Very Hot.\n Seek shade, Stay hydrated and wear sunscreen ";
                //show extremely hot picture box and hide others
                extremelyHotPictureBox.Visible = true;
                extremelyColdPictureBox.Visible = false;
                coldpictureBox.Visible = false;
                coolpictureBox.Visible = false;
                sunnyPictureBox.Visible = false;

            }
            // If none of the above conditions match
            else
            {
                // Hide the weather condition label
                weatherConditionLabel.Visible = false;
                // Hide all weather picture boxes
                extremelyColdPictureBox.Visible = false;
                coldpictureBox.Visible = false;
                coolpictureBox.Visible = false;
                sunnyPictureBox.Visible = false;
                extremelyHotPictureBox.Visible = false;
            }

            // clear the textboxes
            cityTxt.Clear();
            stateComboBox.SelectedIndex= 0;
            tempTxt.Clear();
            dateTimePicker.Value = DateTime.Today;
            // Set focus to city textbox
            cityTxt.Focus();

            // Re-Calculate average temperatures
            CalculateAverageTemperatures();
        }
        //click event handler of clear button
        private void clearButton_Click(object sender, EventArgs e)
        {
            // clear the textboxes
            cityTxt.Clear();
            stateComboBox.SelectedIndex = 0;
            tempTxt.Clear();
            dateTimePicker.Value = DateTime.Today;
            // Set focus to city textbox
            cityTxt.Focus();

        }

        
          // click event handler for highestTemp button
        private void highestTempButton_Click(object sender, EventArgs e)
        {
            //clear any previsiouly selected item
            outputListBox.ClearSelected();

           
            //initialize a variable to store the highest temperature found
            double highestTemperature = double.MinValue;
            // Initialize a list to store the indices of items with the highest temperature
            List<int> maxIndices = new List<int>();

            //loop through each item in the listbox
            for (int i = 0; i<outputListBox.Items.Count; i++)
            {
                // get the current item as a string
                string item = outputListBox.Items[i].ToString();
                // Split the item into parts based on tab delimiter
                string[] parts = item.Split('\t');
              //  Extract the temperature part and remove any extra characters
                string temPart = parts[4].Trim().Split(' ')[0];
                double temp;
                //parse into double
                if(double.TryParse(temPart, out temp))
                {
                    // If the parsed temperature is greater than the highestTemperature
                    if (temp> highestTemperature)
                    {
                        // store it in a highest temperature
                        highestTemperature = temp;
                        // Clear the list of max indices 
                        maxIndices.Clear();
                        //add the current index
                        maxIndices.Add(i);
                    }
                    // If the parsed temperature is equal to the highestTemperature
                    else if (temp== highestTemperature)
                    {
                        // Add the current index to the list of max indices
                        maxIndices.Add(i);
                    }
                }
            }
            // Loop through each index in the list of max indices
            foreach (int index in maxIndices)
            {
                // Set the corresponding item in the outputListBox as selected
                outputListBox.SetSelected(index, true);
            }
        }

        // click event handler for the lowest Temperature
        private void lowestTempButton_Click(object sender, EventArgs e)
        {
            // Clear any previously selected item in the outputListBox
            outputListBox.ClearSelected();

            // Initialize a variable to store the lowest temperature found
            double lowestTemperature =double.MaxValue;
            // Initialize a list to store the indices of items with the lowest temperature
            List<int> lowestIndices = new List<int>();

            // Loop through each item in the outputListBox
            for (int i = 0; i<outputListBox.Items.Count; i++)
            {
                // Get the current item as a string
                string item = outputListBox.Items[i].ToString();
                // Split the item into parts based on tab delimiter
                string[] parts = item.Split('\t');
                // Extract the temperature part and remove any extra characters
                string tempPart = parts[4].Trim().Split(' ')[0];

                double temp;
                // parse the tempPart into double
                if(double.TryParse(tempPart, out temp))
                {
                    // If the parsed temperature is less than the lowestTemperature
                    if (temp < lowestTemperature)
                    {
                        // store temp in a lowestTemperature
                        lowestTemperature = temp;
                        // Clear the list of lowest indices
                        lowestIndices.Clear();
                        // add the current index
                        lowestIndices.Add(i);
                    }
                    // If the parsed temperature is equal to the lowestTemperature
                    else if ( temp== lowestTemperature)
                    {
                        // Add the current index to the list of lowest indices
                        lowestIndices.Add(i);
                    }
                }
            }
            // Loop through each index in the list of lowest indices
            foreach ( int index in lowestIndices)
            {
                // Set the corresponding item in the outputListBox as selected
                outputListBox.SetSelected(index, true);
            }

        }
        // click event handler for remove all button
        private void removeAllButton_Click(object sender, EventArgs e)
        {
            // Delete all data from DB
            deleteAllData();
        }


        // click even thandler for edit button
        private void editButton_Click(object sender, EventArgs e)
        {
            // Temporarily change the SelectionMode to allow single selection
           outputListBox.SelectionMode = SelectionMode.One;

            try
            {
               // check if item is selected in a outputlist box
               if(outputListBox.SelectedItem == null)
               {
                  // If no item is selected, show an error message
                  MessageBox.Show("Please select an item to edit.");
                  //exit the method
                  return;
               }
                // hide the addButton 
                addButton.Visible = false;
                // Show update Button
                updateButton.Visible = true;
                // hide clear button
                clearButton.Visible = false;
                //Show the cancel button
                cancelButton.Visible = true;

               // Get the selected item as a string
               string selectedItem = outputListBox.SelectedItem.ToString();

                // Split the selected item into parts based on tab delimiter
                string[] parts = selectedItem.Split('\t');

                // check if the selected item contains at least 4 parts (date, city, state, temperature)
                if (parts.Length >= 5)
                {
                    // extrct the value in the variables
                    string rowID = parts[0].Trim();
                    string date = parts[1].Trim();
                    string city = parts[2].Trim();
                    string state = parts[3].Trim();
                    string temp = parts[4].Trim().Split(' ')[0];

                    //set the extracted value in the respective textboxes, combobox and the date time picker
                    cityTxt.Text = city;
                    stateComboBox.Text = state;
                    tempTxt.Text = temp;


                    DateTime parsedDate;
                    //  parse the date and set the value of the dateTimePicker
                    if (DateTime.TryParse(date, out parsedDate))
                    {
                        dateTimePicker.Value = parsedDate;
                    }
                    else
                    {
                        // If parsing fails, set the value of dateTimePicker to the current date
                        dateTimePicker.Value = DateTime.Now;
                    }
                }
                else
                {
                    // If the selected item does not contain valid data, show an error message
                    MessageBox.Show("selected item doesnot contain valid data");
                }

            }
            catch (Exception ex)
            {
                // If an exception occurs, show the error message
                MessageBox.Show(ex.Message);
            }
            finally
            {
                // Revert back to allow multiple selections
                outputListBox.SelectionMode = SelectionMode.MultiSimple;
            }


        }

        // Click event handler for Update button
        private void updateButton_Click(object sender, EventArgs e)
        {
            try
            {
                //sets validatedCity with cityTxt input if validateCity returns city name or else shows error message.
                try
                {
                    validatedCity = validateCity(cityTxt.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //set the focus back
                    cityTxt.Focus();
                    //exit the method
                    return;
                }

                //sets validatedState with stateComboBox input if validateState returns a state or else shows error message.
                try
                {
                    validatedState = validateState(stateComboBox.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //set the focus back
                    stateComboBox.Focus();
                    //exit the method
                    return;
                }

                //sets validatedTemp with tempTxt input if validateTemperature returns a valid temp or else shows error message.
                try
                {
                    validatedTemp = validateTemperature(tempTxt.Text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //clear the textbox
                    tempTxt.Clear();
                    //set the focus
                    tempTxt.Focus();
                    // exit the method
                    return;
                }
                // Validates and sets the date from dateTimePicker; shows an error message if invalid.
                try
                {
                    validatedDate = validateDate(dateTimePicker.Value.ToString("MM-dd-yyyy"));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    //set the focus
                    dateTimePicker.Focus();
                    //exit the method
                    return;
                }

                // Retrieves the DataRow from tempTable based on the selected index in outputListBox.
                DataRow row = dataTable.Rows[outputListBox.SelectedIndex];
                // Extracts the EntryID value from the DataRow for updating.
                int rowToUpdate = (int)row["EntryID"];
                // SQL query to update the database record based on the EntryID.
                string updateQuery = "UPDATE Database2 SET InputDate = @date, City = @city, State= @state , Temperature = @temp WHERE EntryID = @rowToUpdate";
                try
                {
                    //open the database connection.
                    conn.Open();
                    // Executes the SQL update query with parameters.
                    using (OleDbCommand command = new OleDbCommand(updateQuery, conn))
                    {
                        command.Parameters.AddWithValue("@date", validatedDate);
                        command.Parameters.AddWithValue("@city", validatedCity);
                        command.Parameters.AddWithValue("@state", validatedState);
                        command.Parameters.AddWithValue("@temp", validatedTemp);
                        command.Parameters.AddWithValue("@rowToUpdate", rowToUpdate);

                        // Executes the update query and returns the number of rows affected.
                        int rowsAffected = command.ExecuteNonQuery();

                    }
                    // Closes the database connection.
                    conn.Close();
                    outputListBox.Items.Clear();
                    fetchData();
                    
                }
                // show error message
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

               
                // check if temp is less than or equal to 0
                if (validatedTemp <= 0)
                {
                    // display the weather condition label
                    weatherConditionLabel.Visible = true;
                    //set the text to the weather condition label according to the temp range
                    weatherConditionLabel.Text = "Freezing.\n Extreme Cold Alert:Stay warm indoors and limit outdoor ";
                    // show the extremelt cold picture box and hide other picture box
                    extremelyColdPictureBox.Visible = true;
                    coldpictureBox.Visible = false;
                    coolpictureBox.Visible = false;
                    sunnyPictureBox.Visible = false;
                    extremelyHotPictureBox.Visible = false;
                }
                // If the temperature is greater than 0 and less than or equal to 30
                else if (validatedTemp <= 30)
                {
                    // display the weather condition label
                    weatherConditionLabel.Visible = true;
                    //set the text to the weather condition label according to the temp range
                    weatherConditionLabel.Text = "Cold.\n Bundle up and Stay warm ";
                    // show cold picture box and hide others
                    coldpictureBox.Visible = true;
                    coolpictureBox.Visible = false;
                    sunnyPictureBox.Visible = false;
                    extremelyHotPictureBox.Visible = false;
                    extremelyColdPictureBox.Visible = false;

                }
                // If the temperature is greater than 30 and less than or equal to 50
                else if (validatedTemp <= 50)
                {
                    // display the weather condition label
                    weatherConditionLabel.Visible = true;
                    //set the text to the weather condition label according to the temp range
                    weatherConditionLabel.Text = "Cool.\n Wear a jacket to keep comfortable ";
                    //show cool picture box and hide others 
                    coolpictureBox.Visible = true;
                    sunnyPictureBox.Visible = false;
                    extremelyHotPictureBox.Visible = false;
                    extremelyColdPictureBox.Visible = false;
                    coldpictureBox.Visible = false;
                }
                // If the temperature is greater than 50 and less than or equal to 100
                else if (validatedTemp <= 100)
                {
                    //display the weather condition label
                    weatherConditionLabel.Visible = true;
                    //set the text to the weather condition label according to the temp range
                    weatherConditionLabel.Text = "Sunny.\n Stay hydrated and wear sunscreen ";
                    // show sunny picture box and hide others
                    sunnyPictureBox.Visible = true;
                    extremelyColdPictureBox.Visible = false;
                    coldpictureBox.Visible = false;
                    coolpictureBox.Visible = false;
                    extremelyHotPictureBox.Visible = false;
                }
                // If the temperature is greater than 100 and less than or equal to 130
                else if (validatedTemp <= 130)
                {
                    //display the weather condition label
                    weatherConditionLabel.Visible = true;
                    //set the text to the weather condition label according to the temp range
                    weatherConditionLabel.Text = "Very Hot.\n Seek shade, Stay hydrated and wear sunscreen ";
                    //show extremely hot picture box and hide others
                    extremelyHotPictureBox.Visible = true;
                    extremelyColdPictureBox.Visible = false;
                    coldpictureBox.Visible = false;
                    coolpictureBox.Visible = false;
                    sunnyPictureBox.Visible = false;
                }
                // If none of the above conditions match
                else
                {
                    // Hide the weather condition label
                    weatherConditionLabel.Visible = false;
                    // Hide all weather picture boxes
                    extremelyColdPictureBox.Visible = false;
                    coldpictureBox.Visible = false;
                    coolpictureBox.Visible = false;
                    sunnyPictureBox.Visible = false;
                    extremelyHotPictureBox.Visible = false;
                }

                // Re-Calculate average temperatures
                CalculateAverageTemperatures();

                // Clear the selected item in the outputListBox
                outputListBox.ClearSelected();

                // clear the textboxes
                cityTxt.Clear();
                stateComboBox.SelectedIndex = 0;
                tempTxt.Clear();
                // set the date to today
                dateTimePicker.Value = DateTime.Today;
                // Set focus to city textbox
                cityTxt.Focus();
            }
            // if exception, show an error message
            catch (Exception ex)
            {
                // show an error message
                MessageBox.Show(ex.Message);
            }
           
                // show the add button
                addButton.Visible = true;
                // hide the update button
                updateButton.Visible = false;
                //show the clear button
                clearButton.Visible = true;
                // Hide the cancel button
                cancelButton.Visible = false;
            
            // clear the outputListbox 
            outputListBox.Items.Clear();
            // fetch the data from the db
            fetchData();
        }
        
        // click event handler for close button
        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        
       
        // method to handle click event on weatherPictureBox
        private void weatherPictureBox_Click_1(object sender, EventArgs e)
        {
            // clear selected item in the outputlistBox
            outputListBox.ClearSelected();

            // Get the position of the mouse click relative to the form
            Point clickLocation = this.PointToClient(MousePosition);

            // Check if the click occurred outside of the searchCityTxt TextBox
            if (!searchCityTxt.Bounds.Contains(clickLocation))
            {
                // Clear the text in the searchCityTxt TextBox
                searchCityTxt.Clear();
            }

        }

        //flag to track if enter key is pressed
        private bool enterPressed = false;
        
        // method to haandle text change event on searchcityTxt textbox
        private void searchCityTxt_TextChanged(object sender, EventArgs e)
        {
            //get the text from searchcityTxt, trimmed, in lowercase
            string searchCity = searchCityTxt.Text.Trim().ToLower();
            bool matchFound = false;

            // if searchcity is empty
            if (string.IsNullOrEmpty(searchCity))
            {
                // clear the selection in outputListBox
                outputListBox.ClearSelected();
                // exit the method
                return;
            }

            // iterate through items in outputListbox
            for (int i =0; i< outputListBox.Items.Count; i++)
            {
                // get the line as a string
                string item = outputListBox.Items[i].ToString();

                //split item by tab character, remove empty spaces
                string[] parts = item.Split (new char[] {'\t'}, StringSplitOptions.RemoveEmptyEntries);


                if (parts.Length >= 2)
                {    
                    // get part 1, trim, in lowercase
                    string city = parts[2].Trim().ToLower();

                    //check if city start with searchCity
                    if (city.StartsWith(searchCity))
                    {
                        //select the item in outputListBox
                        outputListBox.SetSelected(i, true);
                        matchFound = true;
                        
                    }
                    else
                    {
                        // de-select the item in outputListBox
                        outputListBox.SetSelected(i, false);
                    }
                }
            }
           
            // If no match found
            if (!matchFound)
            {
                // show error message
                MessageBox.Show(" No matching city found");
                // clear the textbox
                searchCityTxt.Clear();
                //clear selection in outputListBox
                outputListBox.ClearSelected();
            }
        }

        //  Method to handle key down event
        private void searchCityTxt_KeyDown(object sender, KeyEventArgs e)
        {
            //if enter key is pressed
            if(e.KeyCode == Keys.Enter)
            {
                //set the flag to true
               enterPressed = true;
                
            }// if backspace is pressed and textlength is 
            else if(e.KeyCode == Keys.Back && searchCityTxt.Text.Length ==1)
            {
                   // clear the selection in outputListBox
                    outputListBox.ClearSelected();
                
            }

        }

        //Method to handle key press event
        private void searchCityTxt_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Reset enterPressed flag to false
            enterPressed=false;
        }

        // Method to handle leave event
        private void searchCityTxt_Leave(object sender, EventArgs e)
        {
            // clear text in searchCityTxt textbox
            searchCityTxt.Clear();
        }

        // Method to calculate average temperature for each state and the region
        private void CalculateAverageTemperatures()
        {
            // Dictionary to store total temperature and count of occurrences for each state
            Dictionary<string, Tuple<double, int>> stateData = new Dictionary<string, Tuple<double, int>>();

            // Iterate through the items in the outputListBox
            foreach (var item in outputListBox.Items)
            {
                // split the item string by tab character
                string[] parts = item.ToString().Split('\t');
                //get the state from the item and trim
                string state = parts[3].Trim();
                double temperature;

                // parse the temperature value from the split parts of the current item string     
                if (double.TryParse(parts[4].Trim().Split(' ')[0], out temperature))
                {
                    
                    //check if the state is already present in the stateData Dictionary
                    if (stateData.ContainsKey(state))
                    {
                        //retrieve the tuple associated with the current state  
                        var stateTuple = stateData[state];

                        // Updates the stateData dictionary with the new total temperature and count of occurrences for the current state
                        stateData[state] = Tuple.Create(stateTuple.Item1 + temperature, stateTuple.Item2 + 1);
                    }
                    else
                    {
                        // Initializes the stateData dictionary with the temperature and count of occurrences for the current state.
                        stateData[state] = Tuple.Create(temperature, 1);
                    }
                }
            }

            // Variable to store the total temperature of the entire Midwest region
            double totalRegionTemperature = 0;
            //Variable to count the number of labels representing each state's average temperature
            int regionLabelCount = 0;

            // iterate through each entry in the stateData dictionary
            foreach (var stateEntry in stateData)
            {
                // Retrieves the state from the dictionary entry
                string state = stateEntry.Key;
                // Retrievves the total temperature for the state
                double totalTemperature = stateEntry.Value.Item1;
                //Retrieve the count of occurance for the state
                int count = stateEntry.Value.Item2;

                // calculate the average temperature for the state
                double averageTemperature = totalTemperature / count;

                // Find the label associated with the current state in the averageTemperatureGroupBox controls
                Label stateLabel = averageTemperatureGroupBox.Controls.Find($"{state.ToLower()}AverageLabel", true).FirstOrDefault() as Label;

                // check if the labels for the state is found
                if (stateLabel != null)
                {
                    // Updates the text of the state label to display the average temperature if there are data.
                    stateLabel.Text = count > 0 ? $" {averageTemperature:F2} °F": "";
                    // Increments the regionLabelCount indicating that a label representing state's average temperature is found
                    regionLabelCount++;
                    // Accumulates the total temperature of the entire Midwest region.
                    totalRegionTemperature += averageTemperature;
                }
            }

            // Iterates through each label in the averageTemperatureGroupBox.
            foreach (Label label in averageTemperatureGroupBox.Controls.OfType<Label>())
            {
                // Checks if the label represents the average temperature of a state and if there's no corresponding data in the outputListBox.
                if (label.Name.EndsWith("AverageLabel") && !stateData.ContainsKey(label.Name.Replace("AverageLabel", "").ToUpper()))
                {
                    // Resets the text of the label to empty
                    label.Text = "";
                }
            }

            // Checks if there are labels representing state's average temperature found.
            if (regionLabelCount > 0)
            {
                // Calculates the average temperature for the entire Midwest region.
                double regionAverageTemperature = totalRegionTemperature / stateData.Count;

                // Finds the label for the region average in the averageTemperatureGroupBox controls
                Label regionLabel = averageTemperatureGroupBox.Controls.Find("regionAverageLabel", true).FirstOrDefault() as Label;

                // Checks if the label for the region average is found.
                if (regionLabel != null)
                {
                    // Updates the text of the region average label to display the calculated average temperature.
                    regionLabel.Text = $" {regionAverageTemperature:F2} °F";
                    // Sets the visibility of the region average label to true.
                    regionLabel.Visible = true;
                }
            }
            // Selects only labels representing state's average temperature.
            // Checks if all labels representing state's average temperature are empty.
            bool allAverageLabelsEmpty = averageTemperatureGroupBox.Controls.OfType<Label>()
                .Where(label => label.Name.EndsWith("AverageLabel")) // Select only average labels
                .All(label => string.IsNullOrEmpty(label.Text));
            // Shows/hides the averageTemperatureGroupBox based on whether all state average labels are empty or not.
            averageTemperatureGroupBox.Visible = !allAverageLabelsEmpty;
        }

        // click event handler for cancel button
        private void cancelButton_Click(object sender, EventArgs e)
        {
            // clear the textboxes
            cityTxt.Clear();
            stateComboBox.SelectedIndex = 0;
            tempTxt.Clear();
            dateTimePicker.Value = DateTime.Today;
            // Set focus to city textbox
            cityTxt.Focus();

            // Show add and clear button
            addButton.Visible = true;
            clearButton.Visible = true;
            // hide update and cancel button
            updateButton.Visible = false;
            cancelButton.Visible = false;
            
        }

        // CLick event handler for removeRecordButton
        private void removeRecordButton_Click(object sender, EventArgs e)
        {
            // call the method to remove record one or multiple line
            deleteSingleRow();
        }

        //method called when weatherForm is loaded
        private void weatherForm_Load(object sender, EventArgs e)
        {
            // call the method to fetch data drom the db
            fetchData();
        }

        // Method to save data to the db
        private void saveData(String date, String city, String state, double temperature)
        {
            try
            {
                // Get the number of rows in outputListBox
                int rowCount = outputListBox.Items.Count;

                     // Open the database connection
                    conn.Open();
                     // Creates a new OleDbCommand object associated with the OleDbConnection
                    OleDbCommand cmd = conn.CreateCommand();
                    // Specifies the type of command as text
                    cmd.CommandType = System.Data.CommandType.Text;
                     // Insert query
                    cmd.CommandText = "insert into Database2(InputDate,City,State,Temperature)values('" + date + "','" + city + "','" + state + "','" + temperature + "')";
                    // execute the query
                    cmd.ExecuteNonQuery();
                     // close the database connection
                    conn.Close();
                outputListBox.Items.Clear();
                fetchData();
                          
            }
            catch (Exception ex)
            {
                // show error message if an exception occurs while saving changes
                MessageBox.Show("An error occurred while saving changes to WeatherInfo: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // DataTable to store fetched data
        DataTable dataTable;

        // Method to fetch data from the database
        public void fetchData()
        {
            try
            {
                // Open the database connection
                conn.Open();

                // Define your SELECT query
                string query = "SELECT * FROM Database2";

                // Create a data adapter to execute the query and fill a DataTable
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, conn);
                dataTable = new DataTable();
               

                // Fill the DataTable with the data from the database
                adapter.Fill(dataTable);
                //adapter.Fill(tempTable);

                // Close the connection
                conn.Close();


                       // Iterate through each row in the fetched DataTable
                    for (int i=0; i<dataTable.Rows.Count; i++)
                    {
                        DataRow row = dataTable.Rows[i];
                        string rowID = row["EntryID"].ToString();
                        string date = row["InputDate"].ToString();
                        string city = row["City"].ToString();
                        string state = row["State"].ToString();
                        string temperature = row["Temperature"].ToString();

                        //format the outputline 
                        string outputLine = $"{i+1,+5}\t{date,20}\t{city,22}\t{state,20}\t{temperature + " °F",20}";

                        // add it to the listbox
                        outputListBox.Items.Add(outputLine);
                    }

                    
                // Re-Calculate average temperatures
                CalculateAverageTemperatures();
            }
            //catch exception that might occur during file read
            catch (Exception ex)
            {
                // show error message 
                MessageBox.Show(ex.Message);
            }
        }

        // Method to delete all data from db
        public void deleteAllData()
        {
            // Displays a confirmation dialog box to confirm deletion
            DialogResult result = MessageBox.Show("Continue deleting all records?", "DELETE ALERT", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            // If the user confirms deletion
            if (result == DialogResult.Yes)
            {
                try
                {
                    // Opens the connection to the database
                    conn.Open();

                    // Define the SQL DELETE query
                    string deleteQuery = "DELETE FROM Database2";
                    // Create a command object with the delete query and execute it
                    OleDbCommand command = new OleDbCommand(deleteQuery, conn);
                    int rowsAffected = command.ExecuteNonQuery();
                    // Closes the database connection
                    conn.Close();
                }
                // Catch exception and show error message 
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                //clear the items in the outputListbox
                outputListBox.Items.Clear();

                // Hide the weather condition label
                weatherConditionLabel.Visible = false;
                // Hide all weather picture boxes
                extremelyColdPictureBox.Visible = false;
                coldpictureBox.Visible = false;
                coolpictureBox.Visible = false;
                sunnyPictureBox.Visible = false;
                extremelyHotPictureBox.Visible = false;


                // Re-Calculate average temperatures
                CalculateAverageTemperatures();
            }
            else
            {
                // exit the method
                return;
            }

            
        }
        // method to delete one or multiple record
        public void deleteSingleRow()
        {
            // check if item is selected in a outputlist box
            if (outputListBox.SelectedItem == null)
            {
                // If no item is selected, show an error message
                MessageBox.Show("Please select an item to Remove.");
                //exit the method
                return;
            }

            // List to store the IDs of rows to be deleted
            List<int> rowsToDeleteList = new List<int>();

            // Iterate through selected indices and retrieve row IDs
            foreach (int index in outputListBox.SelectedIndices)
            {
                DataRow row = dataTable.Rows[index];
                string rowID = row["EntryID"].ToString();
                rowsToDeleteList.Add(int.Parse(rowID));
            }
            // Convert list to array
            int[] rowsID = rowsToDeleteList.ToArray();
            // Show a confirmation dialog box to confirm deletion
            DialogResult result = MessageBox.Show("Continue deleting selected records?", "DELETE ALERT", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            // If the user confirms deletion
            if (result == DialogResult.Yes)
            {
                // Define the SQL DELETE query
                string deleteQuery = " DELETE FROM Database2 WHERE [EntryID] =@rowKey";

                // Loop through each row ID and execute delete query
                foreach (var rowID in rowsID)
                {

                    try
                    {

                        
                        // Opens the connection to the database
                        conn.Open();

                        // Create a command object with the delete query and execute it
                        using (OleDbCommand command = new OleDbCommand(deleteQuery, conn))
                        {
                            command.Parameters.AddWithValue("@rowKey", rowID);
                            int rowsAffected = command.ExecuteNonQuery();
                        }
                        // Closes the database connection
                        conn.Close();
                    }
                    // show exception that occured during deletion
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
                // set the focus
                cityTxt.Focus();
                // clear the list box
                outputListBox.Items.Clear();
                // fetch the data from the db
                fetchData();

                // Hide the weather condition label
                weatherConditionLabel.Visible = false;
                // Hide all weather picture boxes
                extremelyColdPictureBox.Visible = false;
                coldpictureBox.Visible = false;
                coolpictureBox.Visible = false;
                sunnyPictureBox.Visible = false;
                extremelyHotPictureBox.Visible = false;

                //Re- Calculate average temperatures
                CalculateAverageTemperatures();
            }
            else
            {
                // exit the method
                return;
            }
            
        }

       
    }
}