using System;
using System.IO;

class Program {
    static string filePath = "tasks.txt";

    static void Main() {
        while (true) {
            Console.WriteLine("\n--- QUẢN LÝ CÔNG VIỆC CÁ NHÂN ---");
            Console.WriteLine("1. Thêm công việc mới");
            Console.WriteLine("2. Xem danh sách công việc");
            Console.WriteLine("3. Thoát");
            Console.Write("Chọn (1-3): ");

            string choice = Console.ReadLine() ?? "";

            switch (choice) {
                case "1": AddTask(); break;
                case "2": ViewTasks(); break;
                case "3": return;
                default: Console.WriteLine("Lựa chọn không hợp lệ!"); break;
            }
        }
    }

    static void AddTask() {
        Console.Write("Nhập nội dung công việc: ");
        string task = Console.ReadLine() ?? "";
        
        try {
            using (StreamWriter sw = File.AppendText(filePath)) {
                sw.WriteLine($"{DateTime.Now:dd/MM/yyyy HH:mm} - {task}");
            }
            Console.WriteLine("Đã lưu công việc thành công!");
        }
        catch (Exception ex) {
            Console.WriteLine($"Lỗi khi lưu file: {ex.Message}");
        }
    }

    static void ViewTasks() {
        if (!File.Exists(filePath)) {
            Console.WriteLine("Chưa có công việc nào được lưu.");
            return;
        }

        Console.WriteLine("\n--- DANH SÁCH CÔNG VIỆC ĐÃ LƯU ---");
        try {
            string[] tasks = File.ReadAllLines(filePath);
            foreach (string line in tasks) {
                Console.WriteLine(line);
            }
        }
        catch (Exception ex) {
            Console.WriteLine($"Lỗi khi đọc file: {ex.Message}");
        }
    }
}