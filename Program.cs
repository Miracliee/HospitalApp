using System;
using System.Collections.Generic;

namespace TrpoLab
{
    /// <summary>
    /// Тип назначения: процедура, лекарство или операция.
    /// </summary>
    enum PrescriptionType
    {
        Procedure, // Процедура
        Medicine, // Лекарство
        Operation // Операция
    }
    /// <summary>
    /// Базовый класс «Человек». Хранит ФИО, общее для всех участников системы.
    /// </summary>
    class Person
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }

        public Person(string lastName = "", string firstName = "", string middleName = "")
        {
            LastName = lastName;
            FirstName = firstName;
            MiddleName = middleName;
        }

        public string GetFIO()
        {
            return LastName + " " + FirstName + " " + MiddleName;
        }
    }

    /// <summary>
    /// Назначение, которое врач делает пациенту.
    /// </summary>
    class Prescription
    {
        public PrescriptionType Type { get; set; }
        public string Description { get; set; }
        public string DateOfIssue { get; set; }
        public bool IsDone { get; set; }
        public string Executor { get; set; }

        public Prescription(PrescriptionType type = PrescriptionType.Procedure,
                            string description = "", string dateOfIssue = "")
        {
            Type = type;
            Description = description;
            DateOfIssue = dateOfIssue;
            IsDone = false;
            Executor = "";
        }

        public string GetTypeName()
        {
            switch (Type)
            {
                case PrescriptionType.Procedure: return "Процедура";
                case PrescriptionType.Medicine: return "Лекарство";
                case PrescriptionType.Operation: return "Операция";
                default: return "Неизвестно";
            }
        }

        public string Print()
        {
            string status = IsDone ? "выполнено (" + Executor + ")" : "не выполнено";
            return GetTypeName() + ": " + Description + " | " + DateOfIssue + " | " + status;
        }
    }

    /// <summary>
    /// Медсестра. Может выполнять только процедуры и лекарства.
    /// </summary>
    class Nurse : Person
    {
        public string Department { get; set; }

        public Nurse(string lastName = "", string firstName = "", string middleName = "",
                     string department = "")
            : base(lastName, firstName, middleName)
        {
            Department = department;
        }

        public bool CanExecute(Prescription prescription)
        {
            return prescription.Type == PrescriptionType.Procedure
                || prescription.Type == PrescriptionType.Medicine;
        }

        public bool Execute(Prescription prescription)
        {
            if (prescription == null || prescription.IsDone || !CanExecute(prescription))
            {
                return false;
            }
            prescription.IsDone = true;
            prescription.Executor = "медсестра " + GetFIO();
            return true;
        }

        public string About()
        {
            return GetFIO() + ", отделение: " + Department;
        }
    }

    /// <summary>
    /// Врач. Определяет диагноз, делает назначения, выполняет любые назначения и выписывает пациентов.
    /// </summary>
    class Doctor : Person
    {
        public string Specialty { get; set; }

        public Doctor(string lastName = "", string firstName = "", string middleName = "",
                      string specialty = "")
            : base(lastName, firstName, middleName)
        {
            Specialty = specialty;
        }

        public void SetDiagnosis(Patient patient, string diagnosis)
        {
            patient.Diagnosis = diagnosis;
        }

        public Prescription Prescribe(Patient patient, PrescriptionType type,
                                      string description, string date)
        {
            if (patient.IsDischarged)
            {
                return null;
            }
            Prescription prescription = new Prescription(type, description, date);
            patient.AddPrescription(prescription);
            return prescription;
        }

        public bool Execute(Prescription prescription)
        {
            if (prescription == null || prescription.IsDone)
            {
                return false;
            }
            prescription.IsDone = true;
            prescription.Executor = "врач " + GetFIO();
            return true;
        }

        public bool DischargePatient(Patient patient, string finalDiagnosis)
        {
            return patient.Discharge(finalDiagnosis);
        }

        public string About()
        {
            return GetFIO() + ", специальность: " + Specialty;
        }
    }

    /// <summary>
    /// Пациент больницы. Наследуется от Person.
    /// </summary>
    class Patient : Person
    {
        public ulong CardNumber { get; set; }
        public ushort BirthYear { get; set; }
        public string Diagnosis { get; set; }
        public bool IsDischarged { get; private set; }
        public string FinalDiagnosis { get; private set; }

        protected List<Prescription> Prescriptions;

        public Patient(string lastName = "", string firstName = "", string middleName = "",
                       ulong cardNumber = 0, ushort birthYear = 0)
            : base(lastName, firstName, middleName)
        {
            CardNumber = cardNumber;
            BirthYear = birthYear;
            Diagnosis = "не установлен";
            FinalDiagnosis = "";
            IsDischarged = false;
            Prescriptions = new List<Prescription>();
        }

        public void AddPrescription(Prescription prescription)
        {
            Prescriptions.Add(prescription);
        }

        public Prescription GetPrescription(int number)
        {
            if (number < 1 || number > Prescriptions.Count)
            {
                return null;
            }
            return Prescriptions[number - 1];
        }

        public int GetPrescriptionCount()
        {
            return Prescriptions.Count;
        }

        public bool Discharge(string finalDiagnosis)
        {
            if (IsDischarged)
            {
                return false;
            }
            FinalDiagnosis = finalDiagnosis;
            IsDischarged = true;
            return true;
        }

        public string Info()
        {
            return "карта №" + CardNumber + ", " + BirthYear + " г.р.";
        }

        public void Print()
        {
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine("Пациент: " + GetFIO() + " (" + Info() + ")");
            Console.WriteLine("Диагноз: " + Diagnosis);
            if (Prescriptions.Count > 0)
            {
                int index = 1;
                Console.WriteLine("Назначения:");
                foreach (Prescription p in Prescriptions)
                {
                    Console.WriteLine(index + ". " + p.Print());
                    index++;
                }
            }
            else
            {
                Console.WriteLine("Назначений нет.");
            }
            if (IsDischarged)
            {
                Console.WriteLine("Выписан. Окончательный диагноз: " + FinalDiagnosis);
            }
            else
            {
                Console.WriteLine("Находится на лечении.");
            }
            Console.WriteLine("----------------------------------------------");
        }
    }

    /// <summary>
    /// Больница: хранит списки врачей, медсестер и пациентов.
    /// </summary>
    class Hospital
    {
        protected string Name;
        protected List<Doctor> Doctors;
        protected List<Nurse> Nurses;
        protected List<Patient> Patients;

        public Hospital(string name = "")
        {
            Name = name;
            Doctors = new List<Doctor>();
            Nurses = new List<Nurse>();
            Patients = new List<Patient>();
        }

        public void AddDoctor(Doctor doctor) { Doctors.Add(doctor); }
        public void AddNurse(Nurse nurse) { Nurses.Add(nurse); }
        public void AddPatient(Patient patient) { Patients.Add(patient); }
        public int GetPatientCount() { return Patients.Count; }

        public Patient GetPatient(int number)
        {
            if (number < 1 || number > Patients.Count)
            {
                return null;
            }
            return Patients[number - 1];
        }

        public Doctor GetDoctor(int number)
        {
            if (number < 1 || number > Doctors.Count) { return null; }
            return Doctors[number - 1];
        }

        public Nurse GetNurse(int number)
        {
            if (number < 1 || number > Nurses.Count) { return null; }
            return Nurses[number - 1];
        }

        public void Print()
        {
            Console.WriteLine("Больница: " + Name);
            if (Patients.Count == 0)
            {
                Console.WriteLine("Пациентов нет!");
                return;
            }
            int index = 1;
            foreach (Patient patient in Patients)
            {
                string status = patient.IsDischarged ? "выписан" : "на лечении";
                Console.WriteLine(index + " | " + patient.GetFIO() + " (" + patient.Info() + ") | " + status);
                index++;
            }
        }
    }

    class Program
    {
        // Вспомогательный метод для безопасного ввода целого числа с проверкой
        static int ReadInt(string prompt)
        {
            string tmpStr;
            int value;
            bool correctInput;
            do
            {
                Console.Write(prompt);
                tmpStr = Console.ReadLine();
                correctInput = int.TryParse(tmpStr, out value);
                if (!correctInput)
                {
                    Console.WriteLine("Ошибка ввода!\nПовторите ввод");
                }
            } while (!correctInput);
            return value;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Информационная система «Больница»");
            Console.Write("Введите название больницы: ");
            string hospitalName = Console.ReadLine();
            Hospital hospital = new Hospital(hospitalName);
            // Добавляем начальных сотрудников для удобства работы
            Doctor defaultDoc = new Doctor("Иванов", "Иван", "Иванович", "Хирург");
            Nurse defaultNurse = new Nurse("Петрова", "Анна", "Сергеевна", "Хирургическое");
            hospital.AddDoctor(defaultDoc);
            hospital.AddNurse(defaultNurse);
            byte selectItem = 0;
            while (selectItem != 8)
            {
                Console.Clear();
                Console.WriteLine("Информационная система «Больница»");
                Console.WriteLine("----------------------------------------------");
                Console.WriteLine("Выберите действие для совершения операции:");
                Console.WriteLine("1 - Добавить пациента");
                Console.WriteLine("2 - Установить диагноз пациенту (Врач)");
                Console.WriteLine("3 - Сделать назначение пациенту (Врач)");
                Console.WriteLine("4 - Выполнить назначение (Медсестра)");
                Console.WriteLine("5 - Выполнить назначение (Врач)");
                Console.WriteLine("6 - Выписать пациента (Врач)");
                Console.WriteLine("7 - Отобразить список пациентов и карту пациента");
                Console.WriteLine("8 - Выход");
                Console.Write("> ");
                string input = Console.ReadLine();
                if (!byte.TryParse(input, out selectItem))
                {
                    selectItem = 0;
                }
                Console.Clear();
                Console.WriteLine("Информационная система «Больница»");
                Console.WriteLine("----------------------------------------------");
                switch (selectItem)
                {
                    case 1:
                        {
                            Patient patient = new Patient();
                            Console.Write("Введите фамилию пациента: ");
                            patient.LastName = Console.ReadLine();
                            Console.Write("Введите имя пациента: ");
                            patient.FirstName = Console.ReadLine();
                            Console.Write("Введите отчество пациента: ");
                            patient.MiddleName = Console.ReadLine();
                            ulong cardNum;
                            bool okCard;
                            do
                            {
                                Console.Write("Введите номер медицинской карты: ");
                                okCard = ulong.TryParse(Console.ReadLine(), out cardNum);
                                if (!okCard) Console.WriteLine("Ошибка ввода!\nПовторите ввод");
                            } while (!okCard);
                            patient.CardNumber = cardNum;
                            ushort birthYear;
                            bool okYear;
                            do
                            {
                                Console.Write("Введите год рождения пациента: ");
                                okYear = ushort.TryParse(Console.ReadLine(), out birthYear);
                                if (!okYear || birthYear < 1900 || birthYear > 2026)
{
                                    okYear = false;
                                    Console.WriteLine("Ошибка ввода!\nПовторите ввод");
                                }
                            } while (!okYear);
                            patient.BirthYear = birthYear;
                            hospital.AddPatient(patient);
                            Console.WriteLine("Пациент успешно добавлен!");
                            break;
                        }
                    case 2:
                        {
                            hospital.Print();
                            if (hospital.GetPatientCount() == 0) break;
                            int pNum = ReadInt("Введите номер пациента: ");
                            Patient patient = hospital.GetPatient(pNum);
                            if (patient == null)
                            {
                                Console.WriteLine("Пациент не найден!");
                                break;
                            }
                            Console.Write("Введите диагноз: ");
                            string diagnosis = Console.ReadLine();
                            defaultDoc.SetDiagnosis(patient, diagnosis);
                            Console.WriteLine("Диагноз установлен врачом: " + defaultDoc.About());
                            break;
                        }
                    case 3:
                        {
                            hospital.Print();
                            if (hospital.GetPatientCount() == 0) break;
                            int pNum = ReadInt("Введите номер пациента: ");
                            Patient patient = hospital.GetPatient(pNum);
                            if (patient == null)
                            {
                                Console.WriteLine("Пациент не найден!");
                                break;
                            }
                            if (patient.IsDischarged)
                            {
                                Console.WriteLine("Ошибка: пациент уже выписан!");
                                break;
                            }
                            int typeNum;
                            do
                            {
                                typeNum = ReadInt("Выберите тип назначения (1 - Процедура, 2 - Лекарство, 3 - Операция): ");
                            } while (typeNum < 1 || typeNum > 3);
                            PrescriptionType pType = (PrescriptionType)(typeNum - 1);
                            Console.Write("Введите описание назначения: ");
                            string desc = Console.ReadLine();
                            Console.Write("Введите дату назначения (ДД.ММ.ГГГГ): ");
                            string date = Console.ReadLine();
                            defaultDoc.Prescribe(patient, pType, desc, date);
                            Console.WriteLine("Назначение успешно добавлено!");
                            break;
                        }
                    case 4:
                        {
                            hospital.Print();
                            if (hospital.GetPatientCount() == 0) break;
                            int pNum = ReadInt("Введите номер пациента: ");
                            Patient patient = hospital.GetPatient(pNum);
                            if (patient == null)
                            {
                                Console.WriteLine("Пациент не найден!");
                                break;
                            }
                            patient.
                                Print();
                            if (patient.GetPrescriptionCount() == 0) break;
                            int prNum = ReadInt("Введите номер назначения для выполнения медсестрой: ");
                            Prescription prescription = patient.GetPrescription(prNum);
                            if (prescription == null)
                            {
                                Console.WriteLine("Назначение не найдено!");
                            }
                            else if (defaultNurse.Execute(prescription))
                            {
                                Console.WriteLine("Назначение успешно выполнено! Исполнитель: " + defaultNurse.About());
                            }
                            else
                            {
                                Console.WriteLine("Невозможно выполнить: назначение уже выполнено или это операция (доступна только врачу)!");
                            }
                            break;
                        }
                    case 5:
                        {
                            hospital.Print();
                            if (hospital.GetPatientCount() == 0) break;
                            int pNum = ReadInt("Введите номер пациента: ");
                            Patient patient = hospital.GetPatient(pNum);
                            if (patient == null)
                            {
                                Console.WriteLine("Пациент не найден!");
                                break;
                            }
                            patient.Print();
                            if (patient.GetPrescriptionCount() == 0) break;
                            int prNum = ReadInt("Введите номер назначения для выполнения врачом: ");
                            Prescription prescription = patient.GetPrescription(prNum);
                            if (prescription == null)
                            {
                                Console.WriteLine("Назначение не найдено!");
                            }
                            else if (defaultDoc.Execute(prescription))
                            {
                                Console.WriteLine("Назначение успешно выполнено! Исполнитель: " + defaultDoc.About());
                            }
                            else
                            {
                                Console.WriteLine("Невозможно выполнить: назначение уже было выполнено ранее!");
                            }
                            break;
                        }
                    case 6:
                        {
                            hospital.Print();
                            if (hospital.GetPatientCount() == 0) break;
                            int pNum = ReadInt("Введите номер пациента для выписки: ");
                            Patient patient = hospital.GetPatient(pNum);
                            if (patient == null)
                            {
                                Console.WriteLine("Пациент не найден!");
                                break;
                            }
                            if (patient.IsDischarged)
                            {
                                Console.WriteLine("Пациент уже выписан!");
                                break;
                            }
                            Console.Write("Введите окончательный диагноз: ");
                            string finalDiag = Console.ReadLine();
                            defaultDoc.DischargePatient(patient, finalDiag);
                            Console.WriteLine("Пациент выписан!");
                            break;
                        }
                    case 7:
                        {
                            hospital.Print();
                            if (hospital.GetPatientCount() > 0)
                            {
                                int pNum = ReadInt("\nВведите номер пациента для просмотра подробной карты (или 0 для возврата): ");
                                if (pNum != 0)
                                {
                                    Patient patient = hospital.GetPatient(pNum);
                                    if (patient != null)
                                    {
                                        patient.Print();
                                    }
                                    else
                                    {
                                        Console.WriteLine("Пациент с таким номером не найден!");
                                    }
                                }
                            }
                            break;
                        }
                    case 8:
                        Console.WriteLine("Завершение работы программы...");
                        break;
                    default:
                        Console.WriteLine("Некорректный пункт меню! Введите число от 1 до 8.");
                        break;
                }
                if (selectItem != 8)
                {
                    Console.WriteLine("\nНажмите 'Ввод' для продолжения...");
                    Console.ReadLine();
                }
            }
        }
    }
}