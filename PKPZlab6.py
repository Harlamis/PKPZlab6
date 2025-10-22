import tkinter as tk
from tkinter import messagebox, ttk
from abc import ABC, abstractmethod

class Person(ABC):
    """
    Абстрактний базовий клас "Персона".
    Містить загальні поля (ім'я, вік) та 4 методи:
    - 2 конкретних (get_age, celebrate_birthday)
    - 2 абстрактних (get_role, calculate_bonus)
    """
    
    def __init__(self, name: str, age: int):
        self.name = name
        self.age = age

    def get_age(self) -> int:
        """Повертає вік персони."""
        return self.age

    def celebrate_birthday(self):
        """Збільшує вік персони на 1."""
        self.age += 1
        print(f"З днем народження, {self.name}! Тепер вам {self.age}.")

    @abstractmethod
    def get_role(self) -> str:
        pass

    @abstractmethod
    def calculate_bonus(self) -> float:
        pass
    
    def display_info(self) -> str:
        return f"Ім'я: {self.name}\nВік: {self.age}"


class Worker(Person):
    def __init__(self, name: str, age: int, shift: str):
        super().__init__(name, age)
        self.shift = shift

    def get_role(self) -> str:
        return "Робітник"

    def calculate_bonus(self) -> float:
        return 1500.0

    def change_shift(self, new_shift: str):
        self.shift = new_shift
        print(f"{self.name} тепер працює у '{new_shift}' зміну.")
        
    def display_info(self) -> str:
        base_info = super().display_info()
        role = self.get_role()
        bonus = self.calculate_bonus()
        return (f"{base_info}\n"
                f"Роль: {role}\n"
                f"Зміна: {self.shift}\n"
                f"Бонус: {bonus:.2f} грн")


class Engineer(Person):    
    def __init__(self, name: str, age: int, specialty: str, salary: float):
        super().__init__(name, age)
        self.specialty = specialty
        self.salary = salary
    def get_role(self) -> str:
        return "Інженер"

    def calculate_bonus(self) -> float:
        return self.salary * 0.10

    def get_department(self) -> str:
        if "software" in self.specialty.lower():
            return "R&D"
        elif "mechanical" in self.specialty.lower():
            return "Виробництво"
        else:
            return "Загальний інженерний відділ"
    
    def display_info(self) -> str:
        base_info = super().display_info()
        role = self.get_role()
        bonus = self.calculate_bonus()
        return (f"{base_info}\n"
                f"Роль: {role}\n"
                f"Спеціальність: {self.specialty}\n"
                f"Зарплата: {self.salary:.2f} грн\n"
                f"Бонус: {bonus:.2f} грн")
class PersonApp:
    def __init__(self, root):
        self.root = root
        self.root.title("DB Персонал")
        self.root.geometry("600x650")

        self.person_database = []

        
        self.input_frame = ttk.LabelFrame(root, text="Додати нову персону")
        self.input_frame.pack(fill="x", padx=10, pady=10)
        
        ttk.Label(self.input_frame, text="Тип:").grid(row=0, column=0, padx=5, pady=5, sticky="w")
        self.person_type = tk.StringVar(value="worker")
        ttk.Radiobutton(self.input_frame, text="Робітник", variable=self.person_type, value="worker", command=self.toggle_fields).grid(row=0, column=1, padx=5, pady=5, sticky="w")
        ttk.Radiobutton(self.input_frame, text="Інженер", variable=self.person_type, value="engineer", command=self.toggle_fields).grid(row=0, column=2, padx=5, pady=5, sticky="w")

        ttk.Label(self.input_frame, text="Ім'я:").grid(row=1, column=0, padx=5, pady=5, sticky="w")
        self.name_entry = ttk.Entry(self.input_frame, width=40)
        self.name_entry.grid(row=1, column=1, columnspan=2, padx=5, pady=5, sticky="w")

        ttk.Label(self.input_frame, text="Вік:").grid(row=2, column=0, padx=5, pady=5, sticky="w")
        self.age_entry = ttk.Entry(self.input_frame, width=10)
        self.age_entry.grid(row=2, column=1, padx=5, pady=5, sticky="w")
        
        self.worker_label = ttk.Label(self.input_frame, text="Зміна:")
        self.worker_label.grid(row=3, column=0, padx=5, pady=5, sticky="w")
        self.shift_entry = ttk.Entry(self.input_frame, width=40)
        self.shift_entry.grid(row=3, column=1, columnspan=2, padx=5, pady=5, sticky="w")

        self.eng_label1 = ttk.Label(self.input_frame, text="Спеціальність:")
        self.eng_label1.grid(row=4, column=0, padx=5, pady=5, sticky="w")
        self.specialty_entry = ttk.Entry(self.input_frame, width=40)
        self.specialty_entry.grid(row=4, column=1, columnspan=2, padx=5, pady=5, sticky="w")

        self.eng_label2 = ttk.Label(self.input_frame, text="Зарплата:")
        self.eng_label2.grid(row=5, column=0, padx=5, pady=5, sticky="w")
        self.salary_entry = ttk.Entry(self.input_frame, width=20)
        self.salary_entry.grid(row=5, column=1, padx=5, pady=5, sticky="w")

        self.add_button = ttk.Button(self.input_frame, text="Додати в базу", command=self.add_person)
        self.add_button.grid(row=6, column=0, columnspan=3, pady=10)

        self.action_frame = ttk.LabelFrame(root, text="Дії з базою")
        self.action_frame.pack(fill="x", padx=10, pady=5)

        self.show_all_button = ttk.Button(self.action_frame, text="Показати всіх", command=self.display_all)
        self.show_all_button.pack(side="left", padx=5, pady=5)
        
        self.search_label = ttk.Label(self.action_frame, text="Пошук за віком (від/до):")
        self.search_label.pack(side="left", padx=10, pady=5)
        
        self.min_age_entry = ttk.Entry(self.action_frame, width=5)
        self.min_age_entry.pack(side="left", padx=2, pady=5)
        self.max_age_entry = ttk.Entry(self.action_frame, width=5)
        self.max_age_entry.pack(side="left", padx=2, pady=5)
        
        self.search_button = ttk.Button(self.action_frame, text="Знайти", command=self.search_by_age)
        self.search_button.pack(side="left", padx=5, pady=5)
        
        self.display_frame = ttk.LabelFrame(root, text="Результат")
        self.display_frame.pack(fill="both", expand=True, padx=10, pady=10)

        self.result_text = tk.Text(self.display_frame, wrap="word", height=20, width=70)
        self.scrollbar = ttk.Scrollbar(self.display_frame, orient="vertical", command=self.result_text.yview)
        self.result_text.config(yscrollcommand=self.scrollbar.set)
        
        self.scrollbar.pack(side="right", fill="y")
        self.result_text.pack(side="left", fill="both", expand=True)
        
        self.toggle_fields()
        self.add_demo_data()
        self.display_all()

    
    def add_demo_data(self):
        self.person_database.append(Worker("Іван Петренко", 35, "Денна"))
        self.person_database.append(Engineer("Олена Ковальчук", 28, "Software Developer", 50000.0))
        self.person_database.append(Worker("Сергій Вовк", 42, "Нічна"))
        self.person_database.append(Engineer("Андрій Мельник", 51, "Mechanical Engineer", 65000.0))

    def toggle_fields(self):
        if self.person_type.get() == "worker":
            self.shift_entry.config(state="normal")
            self.worker_label.config(state="normal")
            self.specialty_entry.config(state="disabled")
            self.salary_entry.config(state="disabled")
            self.eng_label1.config(state="disabled")
            self.eng_label2.config(state="disabled")
        else: 
            self.shift_entry.config(state="disabled")
            self.worker_label.config(state="disabled")
            self.specialty_entry.config(state="normal")
            self.salary_entry.config(state="normal")
            self.eng_label1.config(state="normal")
            self.eng_label2.config(state="normal")

    def clear_text_area(self):
        self.result_text.config(state="normal")
        self.result_text.delete("1.0", tk.END)
        
    def write_to_text_area(self, text):
        self.result_text.insert(tk.END, text)
        self.result_text.config(state="disabled")

    def add_person(self):
        name = self.name_entry.get()
        
        # Валідація
        if not name:
            messagebox.showerror("Помилка", "Ім'я не може бути порожнім.")
            return
            
        try:
            age = int(self.age_entry.get())
            if age <= 0 or age > 120:
                raise ValueError
        except ValueError:
            messagebox.showerror("Помилка", "Будь ласка, введіть коректний вік (1-120).")
            return

        person_type = self.person_type.get()
        
        try:
            if person_type == "worker":
                shift = self.shift_entry.get()
                if not shift:
                    messagebox.showerror("Помилка", "Зміна не може бути порожньою.")
                    return
                new_person = Worker(name, age, shift)
                
            else:
                specialty = self.specialty_entry.get()
                if not specialty:
                    messagebox.showerror("Помилка", "Спеціальність не може бути порожньою.")
                    return
                try:
                    salary = float(self.salary_entry.get())
                    if salary < 0:
                        raise ValueError
                except ValueError:
                    messagebox.showerror("Помилка", "Будь ласка, введіть коректну зарплату.")
                    return
                new_person = Engineer(name, age, specialty, salary)
            
            self.person_database.append(new_person)
            messagebox.showinfo("Успіх", f"{new_person.get_role()} {new_person.name} успішно доданий.")
            
            self.name_entry.delete(0, tk.END)
            self.age_entry.delete(0, tk.END)
            self.shift_entry.delete(0, tk.END)
            self.specialty_entry.delete(0, tk.END)
            self.salary_entry.delete(0, tk.END)
            
            self.display_all()

        except Exception as e:
            messagebox.showerror("Невідома помилка", f"Сталася помилка: {e}")

    def display_all(self):
        self.clear_text_area()
        
        if not self.person_database:
            self.write_to_text_area("База даних порожня.")
            return
            
        output = ""
        for person in self.person_database:
            output += person.display_info()
            output += "\n" + "="*30 + "\n"
            
        self.write_to_text_area(output)

    def search_by_age(self):
        try:
            min_age_str = self.min_age_entry.get()
            max_age_str = self.max_age_entry.get()
            
            min_age = int(min_age_str) if min_age_str else 0
            max_age = int(max_age_str) if max_age_str else 120
            
            if min_age > max_age:
                messagebox.showerror("Помилка", "Мінімальний вік не може бути більшим за максимальний.")
                return

        except ValueError:
            messagebox.showerror("Помилка", "Діапазон віку повинен бути числовим.")
            return

        found_persons = [p for p in self.person_database if min_age <= p.get_age() <= max_age]
        
        self.clear_text_area()
        
        if not found_persons:
            self.write_to_text_area(f"Персон у віковому діапазоні [{min_age}-{max_age}] не знайдено.")
            return
            
        output = f"--- Знайдено {len(found_persons)} персон (вік від {min_age} до {max_age}) ---\n\n"
        for person in found_persons:
            output += person.display_info()
            output += "\n" + "="*30 + "\n"
            
        self.write_to_text_area(output)

if __name__ == "__main__":
    main_window = tk.Tk()
    
    app = PersonApp(main_window)
    
    main_window.mainloop()
