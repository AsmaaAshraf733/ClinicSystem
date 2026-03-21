using ClinicSystem.Application_Layer;
using ClinicSystem.Domain_Layer;
using Spectre.Console;
using System.Text.Json;
using static ClinicSystem.Domain_Layer.Enums;

namespace ClinicSystem
{
    internal class Program
    {
        private static PMSService _PPMService;
        static void Main(string[] args)
        {
            ShowWelcome();
            _PPMService = new PMSService();

            bool exit = false;
            while (!exit)
            {
                DisplayMenu();
                string choice = Console.ReadLine();
                Console.WriteLine("");
                Console.WriteLine("==================================================================");
                switch (choice)
                {
                    case "1":
                        RegisterPatient();
                        Console.WriteLine("");
                        Console.WriteLine("==================================================================");
                        break;

                    case "2":
                        UpdatePatient();
                        Console.WriteLine("");
                        Console.WriteLine("==================================================================");
                        break;

                    case "3":
                        DeletePatient();
                        Console.WriteLine("");
                        Console.WriteLine("==================================================================");
                        break;

                    case "4":
                        ListPatients();
                        Console.WriteLine("");
                        Console.WriteLine("==================================================================");
                        break;

                    case "5":
                        SearchPatient();
                        Console.WriteLine("");
                        Console.WriteLine("==================================================================");
                        break;

                    case "6":
                        CreateAppointment();
                        Console.WriteLine("");
                        Console.WriteLine("==================================================================");
                        break;

                    case "7":
                        UpdateAppointmentStatus();
                        Console.WriteLine("");
                        Console.WriteLine("==================================================================");
                        break;

                    case "8":
                        ViewPatientAppointments();
                        Console.WriteLine("");
                        Console.WriteLine("==================================================================");
                        break;

                    case "9":
                        AddMedicalRecord();
                        Console.WriteLine("");
                        Console.WriteLine("==================================================================");
                        break;

                    case "10":
                        ViewMedicalHistory();
                        Console.WriteLine("");
                        Console.WriteLine("==================================================================");
                        break;

                    case "0":
                        ShowGoodbye();
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        Console.WriteLine("");
                        Console.WriteLine("==================================================================");
                        break;
                }
                if (!exit)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }

            }
            //INTRO
            static void ShowWelcome()
            {
                // Big welcome using Figlet
                AnsiConsole.Write(
                    new FigletText("Smart Clinic")
                        .Centered()
                        .Color(Color.GreenYellow)
                );

                // Optional subtitle
                AnsiConsole.MarkupLine("\n[bold cyan]Welcome to your Smart Clinic Management System![/]\n");

                // Small animated dots to simulate loading
                AnsiConsole.Status()
                    .Spinner(Spinner.Known.Dots)
                    .SpinnerStyle(Style.Parse("green"))
                    .Start("Initializing system...", ctx =>
                    {
                        Thread.Sleep(2000);
                    });

                AnsiConsole.MarkupLine("\n[bold green]System is ready![/]\n");
                Thread.Sleep(1000);
            }

            // OUTRO
            static void ShowGoodbye()
            {
                // Figlet Goodbye
                AnsiConsole.Write(
                    new FigletText("Goodbye!")
                        .Centered()
                        .Color(Color.Orange1)
                );

                // Fancy message panel
                var panel = new Panel("[bold yellow]Thank you for using Smart Clinic![/]\n[cyan]Stay healthy and safe![/]")
                {
                    Border = BoxBorder.Double,
                    Padding = new Padding(2, 1, 2, 1),
                    Header = new PanelHeader("[bold green]Exit[/]", Justify.Center)
                };
                AnsiConsole.Write(panel);

                // Spinner animation for closing
                AnsiConsole.Status()
                    .Spinner(Spinner.Known.BouncingBar)
                    .SpinnerStyle(Style.Parse("green"))
                    .Start("Closing application...", ctx =>
                    {
                        Thread.Sleep(3000);
                    });

                // Confetti/emojis effect
                AnsiConsole.MarkupLine("\n[bold yellow] See you next time! [/]");
                AnsiConsole.MarkupLine("[bold green]Smart Clinic wishes you a great day![/]\n");

                Thread.Sleep(800);
            }

                // ================= PATIENT MANAGEMENT =================
                static void RegisterPatient()
                {
                    AnsiConsole.MarkupLine("\n[bold green]=== ADD NEW PATIENT ===[/]");

                    try
                    {
                        var patient = new Patient_Management();

                        patient.Name = AnsiConsole.Ask<string>("Enter [yellow]Full Name[/]:");
                        patient.Age = AnsiConsole.Ask<int>("Enter [cyan]Age[/]:");
                        patient.Phone = AnsiConsole.Ask<string>("Enter [blue]Phone[/]:");
                        patient.Address = AnsiConsole.Ask<string>("Enter [white]Address[/]:");
                        patient.Gender = AnsiConsole.Prompt(
                            new SelectionPrompt<Gender>()
                                .Title("Select [magenta]Gender[/]:")
                                .AddChoices(Enum.GetValues<Gender>())
                        );
                        patient.BloodType = AnsiConsole.Prompt(
                            new SelectionPrompt<BloodType>()
                                .Title("Select [red]Blood Type[/]:")
                                .AddChoices(Enum.GetValues<BloodType>())
                        );

                        _PPMService.RegisterPatient(patient);

                        AnsiConsole.MarkupLine($"[bold green]Patient registered successfully with ID:[/] [yellow]{patient.Id}[/]");
                    }
                    catch (Exception ex)
                    {
                        AnsiConsole.MarkupLine($"[red]Error adding patient:[/] {ex.Message}");
                    }
                }

                static void UpdatePatient()
                {
                    int patientId = AnsiConsole.Ask<int>("Enter [yellow]Patient ID[/] to update:");

                    var patient = _PPMService.SearchPatient(patientId);
                    if (patient == null)
                    {
                        AnsiConsole.MarkupLine("[red]Patient not found.[/]");
                        return;
                    }

                    patient.Name = AnsiConsole.Ask<string>($"Enter new Name (current: [green]{patient.FirstName} {patient.LastName}[/]):");
                    patient.Age = AnsiConsole.Ask<int>($"Enter new Age (current: [cyan]{patient.Age}[/]):");
                    patient.Phone = AnsiConsole.Ask<string>($"Enter new Phone (current: [blue]{patient.Phone}[/]):");
                    patient.Address = AnsiConsole.Ask<string>($"Enter new Address (current: [white]{patient.Address}[/]):");
                    patient.Gender = AnsiConsole.Prompt(
                        new SelectionPrompt<Gender>()
                            .Title($"Select new Gender (current: [magenta]{patient.Gender}[/]):")
                            .AddChoices(Enum.GetValues<Gender>())
                    );
                    patient.BloodType = AnsiConsole.Prompt(
                        new SelectionPrompt<BloodType>()
                            .Title($"Select new Blood Type (current: [red]{patient.BloodType}[/]):")
                            .AddChoices(Enum.GetValues<BloodType>())
                    );

                    _PPMService.UpdatePatient(patientId);
                    AnsiConsole.MarkupLine("[bold green]Patient information updated successfully.[/]");
                }

                static void DeletePatient()
                {
                    int patientId = AnsiConsole.Ask<int>("Enter [yellow]Patient ID[/] to delete:");

                    var success = _PPMService.DeletePatient(patientId);
                    if (success)
                        AnsiConsole.MarkupLine("[green]Patient deleted successfully.[/]");
                    else
                        AnsiConsole.MarkupLine("[red]Patient not found.[/]");
                }

                static void ListPatients()
                {
                    var patients = _PPMService.ListPatients();
                    if (!patients.Any())
                    {
                        AnsiConsole.MarkupLine("[red]No patients found.[/]");
                        return;
                    }

                    //Console.WriteLine("\n\t=== LIST OF All Patients ===");

                    var table = new Table().Border(TableBorder.Rounded).Centered();
                    table.AddColumn("[yellow]ID[/]");
                    table.AddColumn("[green]Name[/]");
                    table.AddColumn("[cyan]Age[/]");
                    table.AddColumn("[magenta]Gender[/]");
                    table.AddColumn("[red]Blood Type[/]");
                    table.AddColumn("[blue]Phone[/]");
                    table.AddColumn("[white]Address[/]");

                    foreach (var p in patients)
                    {
                        table.AddRow(
                            $"[yellow]{p.Id}[/]",
                            $"[green]{p.Name}[/]",
                            $"[cyan]{p.Age}[/]",
                            $"[magenta]{p.Gender}[/]",
                            $"[red]{p.BloodType}[/]",
                            $"[blue]{p.Phone}[/]",
                            $"[white]{p.Address}[/]"
                        );
                    }

                    AnsiConsole.Write(table);
                }

                static void SearchPatient()
                {
                    int patientId = AnsiConsole.Ask<int>("Enter [yellow]Patient ID[/] to search:");

                    AnsiConsole.Status()
                        .Spinner(Spinner.Known.Dots)
                        .Start("Searching for patient...", ctx => Thread.Sleep(1000));

                    var patient = _PPMService.SearchPatient(patientId);
                    if (patient == null)
                    {
                        AnsiConsole.MarkupLine("[red]Patient not found.[/]");
                        return;
                    }

                    var table = new Table().Border(TableBorder.Rounded).Centered();
                    table.AddColumn("[yellow]ID[/]");
                    table.AddColumn("[green]Name[/]");
                    table.AddColumn("[cyan]Age[/]");
                    table.AddColumn("[magenta]Gender[/]");
                    table.AddColumn("[red]Blood Type[/]");
                    table.AddColumn("[blue]Phone[/]");
                    table.AddColumn("[white]Address[/]");

                    table.AddRow(
                        $"[yellow]{patient.Id}[/]",
                        $"[green]{patient.Name}[/]",
                        $"[cyan]{patient.Age}[/]",
                        $"[magenta]{patient.Gender}[/]",
                        $"[red]{patient.BloodType}[/]",
                        $"[blue]{patient.Phone}[/]",
                        $"[white]{patient.Address}[/]"
                    );

                    AnsiConsole.Write(table);
                }

                // ================= APPOINTMENT MANAGEMENT =================
                static void CreateAppointment()
                {
                    AnsiConsole.MarkupLine("\n[bold green]=== CREATE APPOINTMENT ===[/]");

                    int patientId = AnsiConsole.Ask<int>("Enter [yellow]Patient ID[/]:");
                    var patient = _PPMService.SearchPatient(patientId);
                    if (patient == null)
                    {
                        AnsiConsole.MarkupLine("[red]Patient not found. Please register first.[/]");
                        return;
                    }

                    var appointment = new Appointment_Management();
                    appointment.PatientId = patientId;
                    appointment.DoctorId = AnsiConsole.Ask<int>("Enter [green]Doctor ID[/]:");

                    bool validDate = false;
                    while (!validDate)
                    {
                        var dateInput = AnsiConsole.Ask<string>("Enter [cyan]Appointment Date[/] (yyyy-MM-dd HH:mm):");
                        if (DateTime.TryParse(dateInput, out DateTime date))
                        {
                            if (_PPMService.ViewPatientAppointments(patientId)
                                .Any(a => a.DoctorId == appointment.DoctorId && a.AppointmentDate == date))
                            {
                                AnsiConsole.MarkupLine("[red]Doctor already has an appointment at this time.[/]");
                            }
                            else
                            {
                                appointment.AppointmentDate = date;
                                validDate = true;
                            }
                        }
                        else
                        {
                            AnsiConsole.MarkupLine("[red]Invalid date format.[/]");
                        }
                    }

                    appointment.AppointmentStatus = AppointmentStatus.Scheduled;
                    _PPMService.CreateAppointment(appointment);

                    AnsiConsole.MarkupLine($"[bold green]Appointment created for Patient ID:[/] [yellow]{appointment.PatientId}[/] on [cyan]{appointment.AppointmentDate}[/]");
                }

                static void UpdateAppointmentStatus()
                {
                    int appointmentId = AnsiConsole.Ask<int>("Enter [yellow]Appointment ID[/]:");
                    var status = AnsiConsole.Prompt(
                        new SelectionPrompt<AppointmentStatus>()
                            .Title("Select new status:")
                            .AddChoices(Enum.GetValues<AppointmentStatus>())
                    );

                    _PPMService.UpdateAppointmentStatus(appointmentId, status);
                    AnsiConsole.MarkupLine("[green]Appointment status updated successfully.[/]");
                }

                static void ViewPatientAppointments()
                {
                    int patientId = AnsiConsole.Ask<int>("Enter [yellow]Patient ID[/] to view appointments:");

                    var appointments = _PPMService.ViewPatientAppointments(patientId);
                    if (!appointments.Any())
                    {
                        AnsiConsole.MarkupLine("[red]No appointments found for this patient.[/]");
                        return;
                    }

                    var table = new Table().Border(TableBorder.Rounded).Centered();
                    table.AddColumn("[yellow]Appointment ID[/]");
                    table.AddColumn("[green]Doctor ID[/]");
                    table.AddColumn("[cyan]Date[/]");
                    table.AddColumn("[magenta]Status[/]");

                    foreach (var a in appointments)
                    {
                        table.AddRow(
                            $"[yellow]{a.AppointmentId}[/]",
                            $"[green]{a.DoctorId}[/]",
                            $"[cyan]{a.AppointmentDate:yyyy-MM-dd HH:mm}[/]",
                            $"[magenta]{a.AppointmentStatus}[/]"
                        );
                    }

                    AnsiConsole.Write(table);
                }

                // ================= MEDICAL RECORD =================
                static void AddMedicalRecord()
                {
                    int patientId = AnsiConsole.Ask<int>("Enter [yellow]Patient ID[/]:");
                    var patient = _PPMService.SearchPatient(patientId);
                    if (patient == null)
                    {
                        AnsiConsole.MarkupLine("[red]Patient not found.[/]");
                        return;
                    }

                    var record = new Medical_Record
                    {
                        PatientId = patientId,
                        Diagnosis = AnsiConsole.Ask<string>("Enter [green]Diagnosis[/]:"),
                        Prescription = AnsiConsole.Ask<string>("Enter [cyan]Prescription[/]:"),
                        Notes = AnsiConsole.Ask<string>("Enter [magenta]Notes[/]:"),
                        VisitDate = DateTime.Now
                    };

                    _PPMService.AddMedicalRecord(record);
                    AnsiConsole.MarkupLine("[green]Medical record added successfully.[/]");
                }

                static void ViewMedicalHistory()
                {
                    int patientId = AnsiConsole.Ask<int>("Enter [yellow]Patient ID[/] to view medical history:");

                    var records = _PPMService.ViewMedicalHistory(patientId);
                    if (!records.Any())
                    {
                        AnsiConsole.MarkupLine("[red]No medical records found for this patient.[/]");
                        return;
                    }

                    var table = new Table().Border(TableBorder.Rounded).Centered();
                    table.AddColumn("[yellow]Visit Date[/]");
                    table.AddColumn("[green]Diagnosis[/]");
                    table.AddColumn("[cyan]Prescription[/]");
                    table.AddColumn("[magenta]Notes[/]");

                    foreach (var r in records)
                    {
                        table.AddRow(
                            $"[yellow]{r.VisitDate:yyyy-MM-dd HH:mm}[/]",
                            $"[green]{r.Diagnosis}[/]",
                            $"[cyan]{r.Prescription}[/]",
                            $"[magenta]{r.Notes}[/]"
                        );
                    }

                    AnsiConsole.Write(table);
                }


                // -------------------- Display Menu --------------------
                static void DisplayMenu()
                {

                    AnsiConsole.Clear();

                    // Menu content 
                    string menuContent =
                $@"[grey]==================================================================================[/]
[bold yellow]                         A Small Clinic System                             [/]
[grey]==================================================================================[/]
==                                                                              ==
[cyan]==*************                 Patient Management                **************==[/]
==                                                                              ==
==                          1 - Register New Patient                            ==
==                          2 - Update Patient Information                      ==
==                          3 - Delete Patient                                  ==
==                          4 - List All Patients                               ==
==                          5 - Search for Patient                              ==
==                                                                              ==
[cyan]==*************                 Appointment Management            **************==[/]
==                                                                              ==
==                          6 - Create Appointment                              ==
==                          7 - Update Appointment Status                       ==
==                          8 - View Patient Appointments                       ==
==                                                                              ==
[cyan]==*************                 Medical Record Management         **************==[/]
==                                                                              ==
==                          9  - Add Medical Record                             ==
==                          10 - View Patient Medical History                   ==
==                                                                              ==
[grey]==================================================================================[/]
==                               [red]0 - Exit[/]                                       ==
[grey]==================================================================================[/]";

                    // Create panel with menu contents
                    var panel = new Panel(menuContent)
                        .Border(BoxBorder.Double)
                        .Header("[green]Clinic Menu[/]")
                        .Padding(5, 1, 5, 1); // padding inside panel

                    // Display panel
                    AnsiConsole.Write(panel);

                    AnsiConsole.Markup("\n[bold]Enter your choice:[/] ");
                }
            }
        }

    }
