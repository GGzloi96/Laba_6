using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Text;
using System.Windows;

namespace Laba_6
{
    internal static class DatabaseManager
    {
        private static string pathToDBFile = "C:\\Users\\kenac\\source\\repos\\SQLData\\Flats.db";
        private static SqliteConnection ConnectionDB = new SqliteConnection($"Data Source={pathToDBFile}");

        public static async Task<ObservableCollection<Apartment>> GetAllApartments()
        {
            ObservableCollection<Apartment> aparts = new ObservableCollection<Apartment>();
            ConnectionDB.Open();

            string sql = "SELECT * FROM Apartment;";
            

            SqliteCommand command = new SqliteCommand(sql, ConnectionDB);
            
            SqliteDataReader reader = await command.ExecuteReaderAsync();
            
            if (reader.HasRows)
            {
                while (await reader.ReadAsync())
                {
                   
                    int id = reader.GetInt32(reader.GetOrdinal("ID")); 
                    int apartmentId = reader.GetInt32(reader.GetOrdinal("ApartmentNumber"));
                    string descrip = reader.GetString(reader.GetOrdinal("Description"));

                    aparts.Add(new Apartment(id, apartmentId, descrip));

                   
                    Console.WriteLine($"Room - ID: {id}, ApartmentId: {apartmentId}, Name: {descrip}");
                }
            }
            else
            {
                Console.WriteLine("No aparts found in the database.");
            }
            
            ConnectionDB.Close();

            return aparts;
        }

        public static async Task<ObservableCollection<Room>> GetAllRooms()
        {
            var rooms = new ObservableCollection<Room>();

            ConnectionDB.Open();

            string sql = @"SELECT r.ID, r.ApartmentId, r.Name, ri.Area, ri.Temperature, ri.IsLightOn 
                              FROM Rooms r
                              JOIN RoomInfo ri ON r.Id = ri.RoomId
                              ORDER BY r.Id;";

                var command = new SqliteCommand(sql, ConnectionDB);
                var reader = await command.ExecuteReaderAsync();

                if (reader.HasRows)
                {
                    while (await reader.ReadAsync())
                    {
                        int id = reader.GetInt32(0);
                        int apartId = reader.GetInt32(1);
                        string name = reader.GetString(2);
                        float area = reader.GetFloat(3);
                        int temperature = reader.GetInt32(4);
                        int isLightOn = reader.GetInt32(5);

                        var room = new Room(id, apartId, name, area, temperature, isLightOn);
                        rooms.Add(room);
                    }
                }
            
            ConnectionDB.Close();


            return rooms;
        }

        public static void AddApart(Apartment apart)
        {
            
            ConnectionDB.Open();
            
            SqliteCommand insertCommand = new SqliteCommand($"INSERT INTO Apartment (ApartmentNumber, Description) VALUES ({apart.Number},'{apart.Description}')", ConnectionDB);
            
            insertCommand.ExecuteNonQuery();

            SqliteCommand selectIdCommand = new SqliteCommand("SELECT last_insert_rowid()", ConnectionDB);
            
            object result = selectIdCommand.ExecuteScalar();
            long lastId = -1;
            if (result != null && result != DBNull.Value)
            {
                lastId = (long)result; 
                Console.WriteLine($"Успешно вставлена квартира с ID: {lastId}");
            }

            apart.Id = (int)lastId;
           

            ConnectionDB.Close();
            
        }

        public static void AddRoom(Room room)
        {
           
            ConnectionDB.Open();

            SqliteCommand insertRoom = new SqliteCommand($"INSERT INTO Rooms (ApartmentId, Name) VALUES ({room.ApartId},'{room.Name}')", ConnectionDB);

            SqliteCommand insertRoomInfo = new SqliteCommand($"INSERT INTO RoomInfo (RoomId, Area, Temperature, IsLightOn) VALUES ({room.Id}, {room.Area}, {room.Temperature}, {room.IsLight})", ConnectionDB);
            
            insertRoom.ExecuteNonQuery();

            SqliteCommand selectIdCommand = new SqliteCommand("SELECT last_insert_rowid()", ConnectionDB);
            object result = selectIdCommand.ExecuteScalar();
            long lastId = -1; // Инициализируем переменную для ID
            if (result != null && result != DBNull.Value)
            {
                lastId = (long)result; // ROWID в SQLite это 64-битное целое
            }

            room.Id = (int)lastId;
           
            if (ConnectionDB.State == ConnectionState.Closed) //Проверим на всякий случай соединение
                ConnectionDB.Open();
            insertRoomInfo = new SqliteCommand($"INSERT INTO RoomInfo (RoomId, Area, Temperature, IsLightOn) VALUES ({room.Id}, {room.Area}, {room.Temperature}, {room.IsLight})", ConnectionDB);

            insertRoomInfo.ExecuteNonQuery(); //Выполним вторую команду, теперь она выполнится корректно.



            // Закрываем соединение
            ConnectionDB.Close();
        }

        public static void UpdateApartments(Apartment apart)
        {
            try
            {
                ConnectionDB.Open();

                SqliteCommand command = new SqliteCommand($"UPDATE Apartment SET ApartmentNumber = {apart.Number}, Description = '{apart.Description}' WHERE Id = {apart.Id};", ConnectionDB);

                command.ExecuteNonQuery();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении квартиры: {ex.Message}");
            }

            finally
            {
                ConnectionDB.Close();
            }
           
        }

        public static async Task UpdateRoom(Room room)
        {
            try
            {
                ConnectionDB.Open();

                // Обновление в таблице Rooms
                string sqlRoom = "UPDATE Rooms SET ApartmentId = @apartId, Name = @name WHERE Id = @id;";
                var commandRoom = new SqliteCommand(sqlRoom, ConnectionDB);
                commandRoom.Parameters.AddWithValue("@id", room.Id);
                commandRoom.Parameters.AddWithValue("@apartId", room.ApartId);
                commandRoom.Parameters.AddWithValue("@name", room.Name);
                await commandRoom.ExecuteNonQueryAsync();

                // Обновление в таблице RoomInfo
                string sqlInfo = "UPDATE RoomInfo SET Area = @area, Temperature = @temperature, IsLightOn = @isLightOn WHERE RoomId = @roomId;";
                var commandInfo = new SqliteCommand(sqlInfo, ConnectionDB);
                commandInfo.Parameters.AddWithValue("@roomId", room.Id);
                commandInfo.Parameters.AddWithValue("@area", room.Area);
                commandInfo.Parameters.AddWithValue("@temperature", room.Temperature);
                commandInfo.Parameters.AddWithValue("@isLightOn", room.IsLight);
                await commandInfo.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении квартиры: {ex.Message} Исправте данные и попробуйте еще раз :)");
            }
            finally { ConnectionDB.Close(); }
        }

        public static async Task DeleteApartment(int apartmentId)
        {
            try
            {
                await ConnectionDB.OpenAsync();

                string sql = "DELETE FROM Apartment WHERE Id = @id;";
                var command = new SqliteCommand(sql, ConnectionDB);
                command.Parameters.AddWithValue("@id", apartmentId);
                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении квартиры: {ex.Message}");
            }
            finally
            {
                await ConnectionDB.CloseAsync();
            }
        }

        public static async Task DeleteRoom(int roomId)
        {
            try
            {
                await ConnectionDB.OpenAsync();

                // RoomInfo удалится каскадно благодаря ON DELETE CASCADE
                string sql = "DELETE FROM Rooms WHERE Id = @id;";
                var command = new SqliteCommand(sql, ConnectionDB);
                command.Parameters.AddWithValue("@id", roomId);
                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении комнаты: {ex.Message}");
            }
            finally
            {
                await ConnectionDB.CloseAsync();
            }
        }

    }
}

