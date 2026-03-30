using Microsoft.EntityFrameworkCore;
using RS1_2024_25.API.Data.Models;
using RS1_2024_25.API.Validators;
using System.Security.Cryptography;
using System.Text;

namespace RS1_2024_25.API.Data
{
    public static class SeedData
    {
        public static async Task Initialize(ApplicationDbContext db)
        {
            // ============ SEED ROLES ============
            if (!await db.Roles.AnyAsync())
            {
                db.Roles.AddRange(
                    new Role { Name = "Admin" },
                    new Role { Name = "Organizer" },
                    new Role { Name = "Volunteer" }
                );
                await db.SaveChangesAsync();
                Console.WriteLine("Roles seeded.");
            }

            // Dohvati Role ID-eve iz baze (ne koristimo hardcoded 1,2,3)
            var roleAdmin = await db.Roles.FirstAsync(r => r.Name == "Admin");
            var roleOrganizer = await db.Roles.FirstAsync(r => r.Name == "Organizer");
            var roleVolunteer = await db.Roles.FirstAsync(r => r.Name == "Volunteer");

            // ============ SEED ADMIN ============
            if (!await db.AppUsers.OfType<Admin>().AnyAsync())
            {
                using var hmac = new HMACSHA512();
                db.AppUsers.Add(new Admin
                {
                    Email = "admin@altruo.com",
                    PasswordHash = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes("Admin123!"))),
                    PasswordSalt = Convert.ToBase64String(hmac.Key),
                    PhoneNumber = "000000000",
                    RoleId = roleAdmin.Id,
                    DateOfRegistration = DateTime.UtcNow,
                    City = "Sarajevo",
                    Country = "BiH"
                });
                await db.SaveChangesAsync();
                Console.WriteLine("========================================");
                Console.WriteLine("  ADMIN: admin@altruo.com / Admin123!");
                Console.WriteLine("========================================");
            }

            // ============ SEED CATEGORIES ============
            if (!await db.Categories.AnyAsync())
            {
                db.Categories.AddRange(
                    new Category { Name = "Ekologija", Description = "Zaštita okoliša, čišćenje prirode i sadnja drveća." },
                    new Category { Name = "Obrazovanje", Description = "Poduka, mentorstvo i podrška obrazovnim institucijama." },
                    new Category { Name = "Socijalna pomoć", Description = "Pomoć siromašnim porodicama, djeci bez roditeljske skrbi i starijim osobama." },
                    new Category { Name = "Zdravlje", Description = "Zdravstvene kampanje, donacija krvi i prva pomoć." },
                    new Category { Name = "Sport i rekreacija", Description = "Sportska takmičenja, maratoni i rekreativne aktivnosti." },
                    new Category { Name = "Kultura i tradicija", Description = "Očuvanje kulturne baštine i organizacija kulturnih događaja." }
                );
                await db.SaveChangesAsync();
                Console.WriteLine("Categories seeded.");
            }

            // ============ SEED ORGANIZERS ============
            if (!await db.AppUsers.AnyAsync(u => u.Email == "info@srcebosne.ba"))
            {
                var org1 = new Organizer
                {
                    OrganizerName = "Fondacija Srce Bosne",
                    Address = "Ferhadija 24, Sarajevo",
                    Status = DomainConstants.OrganizerStatus.Approved,
                    Email = "info@srcebosne.ba",
                    PhoneNumber = "033201555",
                    RoleId = roleOrganizer.Id,
                    DateOfRegistration = new DateTime(2023, 3, 15, 0, 0, 0, DateTimeKind.Utc),
                    City = "Sarajevo",
                    Country = "BiH",
                    PasswordHash = HashPwd("Org123!", out var s1),
                    PasswordSalt = s1
                };
                var org2 = new Organizer
                {
                    OrganizerName = "Udruženje Zelena Budućnost",
                    Address = "Bulevar narodne revolucije 12, Mostar",
                    Status = DomainConstants.OrganizerStatus.Approved,
                    Email = "kontakt@zelenabuducnost.ba",
                    PhoneNumber = "036315200",
                    RoleId = roleOrganizer.Id,
                    DateOfRegistration = new DateTime(2022, 9, 8, 0, 0, 0, DateTimeKind.Utc),
                    City = "Mostar",
                    Country = "BiH",
                    PasswordHash = HashPwd("Org123!", out var s2),
                    PasswordSalt = s2
                };
                var org3 = new Organizer
                {
                    OrganizerName = "NVO Mostovi Mira",
                    Address = "Titova 47, Tuzla",
                    Status = DomainConstants.OrganizerStatus.Approved,
                    Email = "office@mostovimiratuzla.ba",
                    PhoneNumber = "035250100",
                    RoleId = roleOrganizer.Id,
                    DateOfRegistration = new DateTime(2021, 6, 20, 0, 0, 0, DateTimeKind.Utc),
                    City = "Tuzla",
                    Country = "BiH",
                    PasswordHash = HashPwd("Org123!", out var s3),
                    PasswordSalt = s3
                };

                db.AppUsers.AddRange(org1, org2, org3);
                await db.SaveChangesAsync();

                db.VerificationRequests.AddRange(
                    new VerificationRequest { OrganizerId = org1.Id, Status = DomainConstants.OrganizerStatus.Approved, SubmittedAt = new DateTime(2023, 3, 16, 0, 0, 0, DateTimeKind.Utc), ReviewedAt = new DateTime(2023, 3, 20, 0, 0, 0, DateTimeKind.Utc) },
                    new VerificationRequest { OrganizerId = org2.Id, Status = DomainConstants.OrganizerStatus.Approved, SubmittedAt = new DateTime(2022, 9, 10, 0, 0, 0, DateTimeKind.Utc), ReviewedAt = new DateTime(2022, 9, 15, 0, 0, 0, DateTimeKind.Utc) },
                    new VerificationRequest { OrganizerId = org3.Id, Status = DomainConstants.OrganizerStatus.Approved, SubmittedAt = new DateTime(2021, 6, 22, 0, 0, 0, DateTimeKind.Utc), ReviewedAt = new DateTime(2021, 6, 28, 0, 0, 0, DateTimeKind.Utc) }
                );
                await db.SaveChangesAsync();
                Console.WriteLine("Organizers + VerificationRequests seeded.");
            }

            // ============ SEED VOLUNTEERS ============
            if (!await db.AppUsers.AnyAsync(u => u.Email == "amra.hadzic@gmail.com"))
            {
                db.AppUsers.AddRange(
                    MakeVolunteer("Amra", "Hadžić", "amra.hadzic@gmail.com", "061234567", "1998-04-12", "Ženski", "Sarajevo", roleVolunteer.Id),
                    MakeVolunteer("Amar", "Begović", "amar.begovic@gmail.com", "062345678", "1995-08-23", "Muški", "Sarajevo", roleVolunteer.Id),
                    MakeVolunteer("Emina", "Softić", "emina.softic@gmail.com", "063456789", "2000-01-30", "Ženski", "Mostar", roleVolunteer.Id),
                    MakeVolunteer("Damir", "Mujić", "damir.mujic@gmail.com", "065567890", "1993-11-05", "Muški", "Tuzla", roleVolunteer.Id),
                    MakeVolunteer("Lejla", "Kovač", "lejla.kovac@gmail.com", "066678901", "2001-07-18", "Ženski", "Banja Luka", roleVolunteer.Id),
                    MakeVolunteer("Eldin", "Alić", "eldin.alic@gmail.com", "061789012", "1997-03-09", "Muški", "Zenica", roleVolunteer.Id),
                    MakeVolunteer("Sanela", "Mahmutović", "sanela.mahmutovic@gmail.com", "062890123", "1999-06-14", "Ženski", "Sarajevo", roleVolunteer.Id)
                );
                await db.SaveChangesAsync();
                Console.WriteLine("Volunteers seeded.");
            }

            // ============ SEED EVENTS + TASKS + USEREVENTS + ASSIGNMENTS ============
            if (!await db.Events.AnyAsync(e => e.Name == "Čišćenje rijeke Bosne – Zenica"))
            {
                var organizers = await db.AppUsers.OfType<Organizer>().ToListAsync();
                var categories = await db.Categories.ToListAsync();

                if (organizers.Count < 3 || categories.Count < 6)
                {
                    Console.WriteLine("UPOZORENJE: Events seed preskočen – organizers ili categories nisu dostupni.");
                    return;
                }

                var org1Id = (organizers.FirstOrDefault(o => o.OrganizerName == "Fondacija Srce Bosne") ?? organizers[0]).Id;
                var org2Id = (organizers.FirstOrDefault(o => o.OrganizerName == "Udruženje Zelena Budućnost") ?? organizers[1]).Id;
                var org3Id = (organizers.FirstOrDefault(o => o.OrganizerName == "NVO Mostovi Mira") ?? organizers[2]).Id;

                var catEkologijaId = (categories.FirstOrDefault(c => c.Name == "Ekologija") ?? categories[0]).ID;
                var catObrazovId = (categories.FirstOrDefault(c => c.Name == "Obrazovanje") ?? categories[1]).ID;
                var catSocId = (categories.FirstOrDefault(c => c.Name == "Socijalna pomoć") ?? categories[2]).ID;
                var catSportId = (categories.FirstOrDefault(c => c.Name == "Sport i rekreacija") ?? categories[4]).ID;
                var catKulturaId = (categories.FirstOrDefault(c => c.Name == "Kultura i tradicija") ?? categories[5]).ID;

                // ── PROŠLI (completed) ──
                var ev1 = new Event { Name = "Čišćenje rijeke Bosne – Zenica", Description = "Volonterska akcija čišćenja korita rijeke Bosne u okolici Zenice. Skupljeno je više od dvije tone otpada uz učešće 85 volontera.", Location = "Zenica, obala rijeke Bosne", StartDate = new DateTime(2025, 4, 5, 9, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2025, 4, 6, 17, 0, 0, DateTimeKind.Utc), OrganizerId = org2Id, CreatedAt = new DateTime(2025, 3, 10, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Completed, CategoryId = catEkologijaId };
                var ev2 = new Event { Name = "Pružimo ruku starima – Sarajevo", Description = "Posjete starijim osobama u domovima na području Sarajevskog kantona. Dijeljeni paketi hrane i higijene.", Location = "Sarajevo, Dom za stare 'Otoka'", StartDate = new DateTime(2025, 11, 8, 10, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2025, 11, 8, 16, 0, 0, DateTimeKind.Utc), OrganizerId = org1Id, CreatedAt = new DateTime(2025, 10, 15, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Completed, CategoryId = catSocId };
                var ev3 = new Event { Name = "Zimska humanitarna akcija – Tuzla", Description = "Prikupljanje i distribucija zimske odjeće i potrepština za socijalno ugrožene porodice u Tuzlanskom kantonu.", Location = "Tuzla, Sportska hala Mejdan", StartDate = new DateTime(2025, 12, 20, 9, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2025, 12, 21, 18, 0, 0, DateTimeKind.Utc), OrganizerId = org3Id, CreatedAt = new DateTime(2025, 11, 25, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Completed, CategoryId = catSocId };
                // ── AKTIVNI ──
                var ev4 = new Event { Name = "Proljetna sadnja drveća – Sarajevo 2026", Description = "Zajednička sadnja autohtonih vrsta drveća na degradiranim površinama oko Sarajeva. Cilj je zasaditi 500 sadnica u saradnji s Kantonalnom upravom za šumarstvo.", Location = "Sarajevo, Trebević i okolina", StartDate = new DateTime(2026, 5, 3, 9, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2026, 5, 20, 17, 0, 0, DateTimeKind.Utc), OrganizerId = org2Id, CreatedAt = new DateTime(2026, 5, 10, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active, CategoryId = catEkologijaId };
                var ev5 = new Event { Name = "Volonteri za školu – Tuzla", Description = "Besplatne instrukcije učenicima iz matematike, fizike i engleskog. Volonteri su studenti Univerziteta u Tuzli.", Location = "Tuzla, OŠ 'Slavinovići'", StartDate = new DateTime(2026, 5, 10, 8, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2026, 5, 25, 14, 0, 0, DateTimeKind.Utc), OrganizerId = org3Id, CreatedAt = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active, CategoryId = catObrazovId };
                // ── BUDUĆI ──
                var ev6 = new Event { Name = "Sarajevo Maraton Solidarnosti 2026", Description = "Humanitarni maraton kroz historijsku jezgru Sarajeva. Prihodi idu u fond za liječenje djece oboljele od rijetkih bolesti.", Location = "Sarajevo, Baščaršija – Ilidža", StartDate = new DateTime(2026, 6, 14, 7, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2026, 6, 14, 16, 0, 0, DateTimeKind.Utc), OrganizerId = org1Id, CreatedAt = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active, CategoryId = catSportId };
                var ev7 = new Event { Name = "Ljetni kamp za djecu bez roditeljske skrbi", Description = "Sedmodnevni ljetni kamp na Jablaničkom jezeru za djecu iz centara za socijalni rad FBiH.", Location = "Konjic, Jablaničko jezero", StartDate = new DateTime(2026, 7, 12, 10, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2026, 7, 19, 12, 0, 0, DateTimeKind.Utc), OrganizerId = org1Id, CreatedAt = new DateTime(2026, 6, 5, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active, CategoryId = catSocId };
                var ev8 = new Event { Name = "Festival kulture i tradicije BiH – Mostar", Description = "Dvodnevni festival u Starom gradu Mostara: sevdalinka, stari zanati, lokalna gastronomija i narodne nošnje.", Location = "Mostar, Stari grad – Stara čaršija", StartDate = new DateTime(2026, 9, 18, 10, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2026, 9, 19, 22, 0, 0, DateTimeKind.Utc), OrganizerId = org2Id, CreatedAt = new DateTime(2026, 5, 20, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active, CategoryId = catKulturaId };

                db.Events.AddRange(ev1, ev2, ev3, ev4, ev5, ev6, ev7, ev8);
                await db.SaveChangesAsync();
                Console.WriteLine("Events seeded.");

                // ── TASKS ──
                db.MyTasks.AddRange(
                    // ev1
                    new MyTask { EventId = ev1.ID, Name = "Prikupljanje otpada uz obalu", Description = "Skupljanje krupnog i sitnog otpada duž 3 km obale rijeke Bosne.", RequiredVolunteers = 30 },
                    new MyTask { EventId = ev1.ID, Name = "Razvrstavanje i transport", Description = "Razvrstavanje otpada po vrstama i utovar u vozila.", RequiredVolunteers = 15 },
                    new MyTask { EventId = ev1.ID, Name = "Edukacija prolaznika", Description = "Dijeljenje letaka i kratka edukacija o zaštiti vodnih resursa.", RequiredVolunteers = 10 },
                    // ev2
                    new MyTask { EventId = ev2.ID, Name = "Podjela humanitarnih paketa", Description = "Priprema i podjela paketa hrane i higijene korisnicima doma.", RequiredVolunteers = 20 },
                    new MyTask { EventId = ev2.ID, Name = "Kulturno-zabavni program", Description = "Priprema i izvođenje muzičkog programa i igara s korisnicima.", RequiredVolunteers = 8 },
                    // ev3
                    new MyTask { EventId = ev3.ID, Name = "Prijem i sortiranje donacija", Description = "Sortiranje zimske odjeće prema veličinama i stanju.", RequiredVolunteers = 25 },
                    new MyTask { EventId = ev3.ID, Name = "Pakovanje i distribucija", Description = "Formiranje paketa i organizirana distribucija korisnicima.", RequiredVolunteers = 20 },
                    new MyTask { EventId = ev3.ID, Name = "Registracija korisnika", Description = "Vođenje evidencije korisnika koji primaju pomoć.", RequiredVolunteers = 5 },
                    // ev4
                    new MyTask { EventId = ev4.ID, Name = "Priprema terena za sadnju", Description = "Kopanje rupa i priprema tla na označenim lokacijama na Trebeviću.", RequiredVolunteers = 20 },
                    new MyTask { EventId = ev4.ID, Name = "Sadnja sadnica", Description = "Sadnja autohtonih vrsta drveća (hrast, bukva, javor).", RequiredVolunteers = 40 },
                    new MyTask { EventId = ev4.ID, Name = "Zalijevanje i obilježavanje", Description = "Inicijalno zalijevanje i postavljanje zaštitnih kolaca.", RequiredVolunteers = 15 },
                    // ev5
                    new MyTask { EventId = ev5.ID, Name = "Instrukcije iz matematike", Description = "Grupne i individualne instrukcije za učenike 7.–9. razreda.", RequiredVolunteers = 10 },
                    new MyTask { EventId = ev5.ID, Name = "Instrukcije iz engleskog", Description = "Konverzacijska praksa i gramatika za sve razrede.", RequiredVolunteers = 8 },
                    new MyTask { EventId = ev5.ID, Name = "Radionica IT vještina", Description = "Osnove računarstva za učenike bez pristupa tehnologiji.", RequiredVolunteers = 5 },
                    // ev6
                    new MyTask { EventId = ev6.ID, Name = "Vodič na trasi", Description = "Stajanje na tačkama trase i usmjeravanje trkača.", RequiredVolunteers = 30 },
                    new MyTask { EventId = ev6.ID, Name = "Osvježavajuće stanice", Description = "Podjela vode i energetskih napitaka trkačima.", RequiredVolunteers = 20 },
                    new MyTask { EventId = ev6.ID, Name = "Medicinska podrška", Description = "Pružanje prve pomoći i komunikacija s medicinskim timom.", RequiredVolunteers = 10 },
                    new MyTask { EventId = ev6.ID, Name = "Registracija trkača", Description = "Registracija prijavljenih trkača i podjela startnih paketa.", RequiredVolunteers = 15 },
                    // ev7
                    new MyTask { EventId = ev7.ID, Name = "Organizacija sportskih aktivnosti", Description = "Vođenje sportskih igara, plivanja i planinarenja za djecu.", RequiredVolunteers = 12 },
                    new MyTask { EventId = ev7.ID, Name = "Kreativne radionice", Description = "Radionice slikarstva, keramike i muzike.", RequiredVolunteers = 8 },
                    new MyTask { EventId = ev7.ID, Name = "Pratnja i briga o djeci", Description = "Nadzor i briga o djeci tokom svih aktivnosti kampa.", RequiredVolunteers = 15 },
                    // ev8
                    new MyTask { EventId = ev8.ID, Name = "Postavljanje štandova", Description = "Montaža i ukrašavanje štandova za izlagače zanata i hrane.", RequiredVolunteers = 20 },
                    new MyTask { EventId = ev8.ID, Name = "Koordinacija nastupa na bini", Description = "Tehničko-organizacijska podrška muzičkim i folklornim nastupima.", RequiredVolunteers = 10 },
                    new MyTask { EventId = ev8.ID, Name = "Recepcija za posjetioce", Description = "Dočekivanje posjetilaca i usmjeravanje po prostoru festivala.", RequiredVolunteers = 12 }
                );
                await db.SaveChangesAsync();
                Console.WriteLine("Tasks seeded.");

                // ── USER EVENTS & TASK ASSIGNMENTS ──
                var volunteers = await db.AppUsers.OfType<Volunteer>().ToListAsync();
                if (volunteers.Count >= 5)
                {
                    var v1 = volunteers[0];
                    var v2 = volunteers[1];
                    var v3 = volunteers[2];
                    var v4 = volunteers[3];
                    var v5 = volunteers[4];

                    db.UserEvents.AddRange(
                        // Prošli
                        new UserEvent { UserId = v1.Id, EventId = ev1.ID, Status = DomainConstants.UserEventStatus.Assigned },
                        new UserEvent { UserId = v2.Id, EventId = ev1.ID, Status = DomainConstants.UserEventStatus.Assigned },
                        new UserEvent { UserId = v3.Id, EventId = ev1.ID, Status = DomainConstants.UserEventStatus.Assigned },
                        new UserEvent { UserId = v1.Id, EventId = ev2.ID, Status = DomainConstants.UserEventStatus.Assigned },
                        new UserEvent { UserId = v4.Id, EventId = ev2.ID, Status = DomainConstants.UserEventStatus.Assigned },
                        new UserEvent { UserId = v2.Id, EventId = ev3.ID, Status = DomainConstants.UserEventStatus.Assigned },
                        new UserEvent { UserId = v5.Id, EventId = ev3.ID, Status = DomainConstants.UserEventStatus.Assigned },
                        // Aktivni
                        new UserEvent { UserId = v1.Id, EventId = ev4.ID, Status = DomainConstants.UserEventStatus.SignedUp },
                        new UserEvent { UserId = v3.Id, EventId = ev4.ID, Status = DomainConstants.UserEventStatus.SignedUp },
                        new UserEvent { UserId = v5.Id, EventId = ev4.ID, Status = DomainConstants.UserEventStatus.SignedUp },
                        new UserEvent { UserId = v2.Id, EventId = ev5.ID, Status = DomainConstants.UserEventStatus.SignedUp },
                        new UserEvent { UserId = v4.Id, EventId = ev5.ID, Status = DomainConstants.UserEventStatus.SignedUp },
                        // Budući
                        new UserEvent { UserId = v1.Id, EventId = ev6.ID, Status = DomainConstants.UserEventStatus.SignedUp },
                        new UserEvent { UserId = v2.Id, EventId = ev6.ID, Status = DomainConstants.UserEventStatus.SignedUp },
                        new UserEvent { UserId = v3.Id, EventId = ev6.ID, Status = DomainConstants.UserEventStatus.SignedUp },
                        new UserEvent { UserId = v4.Id, EventId = ev7.ID, Status = DomainConstants.UserEventStatus.SignedUp },
                        new UserEvent { UserId = v5.Id, EventId = ev7.ID, Status = DomainConstants.UserEventStatus.SignedUp }
                    );
                    await db.SaveChangesAsync();

                    var allTasks = await db.MyTasks.ToListAsync();
                    var tEv1 = allTasks.Where(t => t.EventId == ev1.ID).ToList();
                    var tEv2 = allTasks.Where(t => t.EventId == ev2.ID).ToList();
                    var tEv4 = allTasks.Where(t => t.EventId == ev4.ID).ToList();
                    var tEv5 = allTasks.Where(t => t.EventId == ev5.ID).ToList();

                    var assignments = new List<EventTaskAssignment>();
                    if (tEv1.Count >= 2)
                    {
                        assignments.Add(new EventTaskAssignment { TaskId = tEv1[0].ID, VolunteerId = v1.Id, AssignedAt = ev1.StartDate, Status = DomainConstants.TaskAssignmentStatus.Completed });
                        assignments.Add(new EventTaskAssignment { TaskId = tEv1[0].ID, VolunteerId = v2.Id, AssignedAt = ev1.StartDate, Status = DomainConstants.TaskAssignmentStatus.Completed });
                        assignments.Add(new EventTaskAssignment { TaskId = tEv1[1].ID, VolunteerId = v3.Id, AssignedAt = ev1.StartDate, Status = DomainConstants.TaskAssignmentStatus.Completed });
                    }
                    if (tEv2.Count >= 2)
                    {
                        assignments.Add(new EventTaskAssignment { TaskId = tEv2[0].ID, VolunteerId = v1.Id, AssignedAt = ev2.StartDate, Status = DomainConstants.TaskAssignmentStatus.Completed });
                        assignments.Add(new EventTaskAssignment { TaskId = tEv2[1].ID, VolunteerId = v4.Id, AssignedAt = ev2.StartDate, Status = DomainConstants.TaskAssignmentStatus.Completed });
                    }
                    if (tEv4.Count >= 2)
                    {
                        assignments.Add(new EventTaskAssignment { TaskId = tEv4[0].ID, VolunteerId = v1.Id, AssignedAt = ev4.StartDate, Status = DomainConstants.TaskAssignmentStatus.InProgress });
                        assignments.Add(new EventTaskAssignment { TaskId = tEv4[1].ID, VolunteerId = v3.Id, AssignedAt = ev4.StartDate, Status = DomainConstants.TaskAssignmentStatus.InProgress });
                        assignments.Add(new EventTaskAssignment { TaskId = tEv4[1].ID, VolunteerId = v5.Id, AssignedAt = ev4.StartDate, Status = DomainConstants.TaskAssignmentStatus.InProgress });
                    }
                    if (tEv5.Count >= 2)
                    {
                        assignments.Add(new EventTaskAssignment { TaskId = tEv5[0].ID, VolunteerId = v2.Id, AssignedAt = ev5.StartDate, Status = DomainConstants.TaskAssignmentStatus.InProgress });
                        assignments.Add(new EventTaskAssignment { TaskId = tEv5[1].ID, VolunteerId = v4.Id, AssignedAt = ev5.StartDate, Status = DomainConstants.TaskAssignmentStatus.InProgress });
                    }
                    if (assignments.Any())
                    {
                        db.EventTaskAssignments.AddRange(assignments);
                        await db.SaveChangesAsync();
                    }
                    Console.WriteLine("UserEvents and EventTaskAssignments seeded.");
                }
            }


            // ── DODATNI DOGAĐAJI ZA TESTIRANJE FILTERA ───────────────────────────
            if (!await db.Events.AnyAsync(e => e.Name == "Akcija čišćenja Skenderije – Sarajevo"))
            {
                var organizers = await db.AppUsers.OfType<Organizer>().ToListAsync();
                var categories = await db.Categories.ToListAsync();

                var org1Id = (organizers.FirstOrDefault(o => o.OrganizerName == "Fondacija Srce Bosne") ?? organizers[0]).Id;
                var org2Id = (organizers.FirstOrDefault(o => o.OrganizerName == "Udruženje Zelena Budućnost") ?? organizers[1]).Id;
                var org3Id = (organizers.FirstOrDefault(o => o.OrganizerName == "NVO Mostovi Mira") ?? organizers[2]).Id;

                var catEk = (categories.FirstOrDefault(c => c.Name == "Ekologija") ?? categories[0]).ID;
                var catOb = (categories.FirstOrDefault(c => c.Name == "Obrazovanje") ?? categories[1]).ID;
                var catSoc = (categories.FirstOrDefault(c => c.Name == "Socijalna pomoć") ?? categories[2]).ID;
                var catZdr = (categories.FirstOrDefault(c => c.Name == "Zdravlje") ?? categories[3]).ID;
                var catSp = (categories.FirstOrDefault(c => c.Name == "Sport i rekreacija") ?? categories[4]).ID;
                var catKul = (categories.FirstOrDefault(c => c.Name == "Kultura i tradicija") ?? categories[5]).ID;

                var extra = new List<Event>
                {
                    // ── SARAJEVO ─────────────────────────────────────────────────
                    new Event { Name = "Akcija čišćenja Skenderije – Sarajevo",
                        Description = "Čišćenje parka i okolnih površina na Skenderiji. Prošlogodišnja akcija privukla je 120 volontera.",
                        Location = "Sarajevo, Park Skenderija", OrganizerId = org2Id, CategoryId = catEk,
                        StartDate = new DateTime(2026, 5, 9, 9, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 5, 9,14, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 4,20, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active },

                    new Event { Name = "Donacija krvi – Sarajevo Maj",
                        Description = "Akcija dobrovoljnog davanja krvi u saradnji s Institutom za transfuzijsku medicinu FBiH.",
                        Location = "Sarajevo, Institut za transfuzijsku medicinu", OrganizerId = org1Id, CategoryId = catZdr,
                        StartDate = new DateTime(2026, 5,16, 8, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 5,16,14, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 4,25, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active },

                    new Event { Name = "Besplatne instrukcije – Sarajevo",
                        Description = "Volonteri-studenti Prirodno-matematičkog fakulteta pružaju besplatne instrukcije iz STEM predmeta za učenike osnovnih škola.",
                        Location = "Sarajevo, PMF Sarajevo", OrganizerId = org1Id, CategoryId = catOb,
                        StartDate = new DateTime(2026, 5,23, 9, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 5,23,13, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 4,30, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active },

                    new Event { Name = "Sadnja drveća Ilidža – Sarajevo",
                        Description = "Ekološka akcija sadnje autohtonih vrsta na degradiranim površinama u općini Ilidža.",
                        Location = "Sarajevo, Ilidža – Butmir", OrganizerId = org2Id, CategoryId = catEk,
                        StartDate = new DateTime(2026, 6, 6, 8, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 6, 6,15, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 5, 5, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active },

                    new Event { Name = "Humanitarni bazar – Sarajevo",
                        Description = "Prodaja ručno izrađenih predmeta, hrane i kolača u organizaciji lokalne zajednice. Prihodi za djecu s posebnim potrebama.",
                        Location = "Sarajevo, Vijećnica", OrganizerId = org1Id, CategoryId = catSoc,
                        StartDate = new DateTime(2026, 6,20,10, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 6,20,18, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 5,15, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active },

                    new Event { Name = "Sportski dan za djecu – Sarajevo",
                        Description = "Dan sporta i rekreacije za djecu osnovnoškolskog uzrasta na Olimpijskom stadionu Koševo.",
                        Location = "Sarajevo, Stadion Koševo", OrganizerId = org1Id, CategoryId = catSp,
                        StartDate = new DateTime(2026, 7, 4, 9, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 7, 4,17, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 5,20, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active },

                    // ── MOSTAR ───────────────────────────────────────────────────
                    new Event { Name = "Čišćenje obale Neretve – Mostar",
                        Description = "Volonterska akcija čišćenja obale rijeke Neretve u centru Mostara. Organizuje se svake godine pred ljetnu turističku sezonu.",
                        Location = "Mostar, obala rijeke Neretve", OrganizerId = org2Id, CategoryId = catEk,
                        StartDate = new DateTime(2026, 5, 2, 8, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 5, 2,14, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 4,10, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active },

                    new Event { Name = "Ljetna škola čitanja – Mostar",
                        Description = "Besplatni program čitanja i pisanja za djecu predškolskog i ranog školskog uzrasta tokom ljetnog raspusta.",
                        Location = "Mostar, Gradska biblioteka", OrganizerId = org3Id, CategoryId = catOb,
                        StartDate = new DateTime(2026, 7,13, 9, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 7,17,12, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),Status = DomainConstants.EventStatus.Active },

                    new Event { Name = "Donacija krvi – Mostar Juni",
                        Description = "Redovna akcija dobrovoljnog davanja krvi u Mostaru pred ljetnu sezonu.",
                        Location = "Mostar, Klinička bolnica Mostar", OrganizerId = org3Id, CategoryId = catZdr,
                        StartDate = new DateTime(2026, 6,13, 8, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 6,13,13, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 5,10, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active },

                    // ── TUZLA ────────────────────────────────────────────────────
                    new Event { Name = "Zelena Tuzla – sadnja i uređenje parkova",
                        Description = "Uređenje javnih zelenih površina i sadnja sezonskog cvijeća u parkovima Tuzle.",
                        Location = "Tuzla, Park Slana Banja", OrganizerId = org3Id, CategoryId = catEk,
                        StartDate = new DateTime(2026, 5,30, 8, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 5,30,14, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 4,28, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active },

                    new Event { Name = "Volonteri za starije – Tuzla",
                        Description = "Posjete starijim osobama koje žive same, pomoć u kući i nabavka potrepština.",
                        Location = "Tuzla, Centri za socijalni rad", OrganizerId = org3Id, CategoryId = catSoc,
                        StartDate = new DateTime(2026, 6, 7,10, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 6, 7,16, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 5, 5, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active },

                    new Event { Name = "Tuzlanski polumaraton solidarnosti",
                        Description = "Humanitarni polumaraton kroz Tuzlu. Svi volonteri potrebni na trasama, stanicama i cilju.",
                        Location = "Tuzla, Centar grada – Trg slobode", OrganizerId = org3Id, CategoryId = catSp,
                        StartDate = new DateTime(2026, 9, 5, 7, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 9, 5,13, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active},

                    // ── ZENICA ───────────────────────────────────────────────────
                    new Event { Name = "Čišćenje rijeke Bosne – Zenica Proljeće",
                        Description = "Proljetna edicija popularne akcije čišćenja obale Bosne. Nastavak tradicije iz 2025. godine.",
                        Location = "Zenica, obala rijeke Bosne – Kamberovića polje", OrganizerId = org2Id, CategoryId = catEk,
                        StartDate = new DateTime(2026, 5,23, 8, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 5,23,15, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 4,22, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active },

                    new Event { Name = "Edukativna radionica za djecu – Zenica",
                        Description = "Interaktivna radionica iz prirodnih nauka za djecu uzrasta 8–12 godina. Eksperimenti, kvizovi i nagrade.",
                        Location = "Zenica, Dom kulture Zenica", OrganizerId = org2Id, CategoryId = catOb,
                        StartDate = new DateTime(2026, 6,27,10, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 6,27,14, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 5,25, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active },

                    // ── BANJA LUKA ───────────────────────────────────────────────
                    new Event { Name = "Ekološki maraton – Banja Luka",
                        Description = "Kombinacija čišćenja obale Vrbasa i rekreativnog trčanja. Svaki učesnik čisti 1 km trase.",
                        Location = "Banja Luka, obala rijeke Vrbas", OrganizerId = org2Id, CategoryId = catSp,
                        StartDate = new DateTime(2026, 6, 6, 8, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 6, 6,13, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 5, 1, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active },

                    new Event { Name = "Kulturno veče – Banja Luka",
                        Description = "Večer narodne muzike, plesa i zanata na Kastelu. Volonteri pomažu u organizaciji i dočeku gostiju.",
                        Location = "Banja Luka, Kastel tvrđava", OrganizerId = org1Id, CategoryId = catKul,
                        StartDate = new DateTime(2026, 8,15,17, 0, 0, DateTimeKind.Utc),
                        EndDate   = new DateTime(2026, 8,15,22, 0, 0, DateTimeKind.Utc),
                        CreatedAt = new DateTime(2026, 6,10, 0, 0, 0, DateTimeKind.Utc), Status = DomainConstants.EventStatus.Active },
                };

                await db.Events.AddRangeAsync(extra);
                await db.SaveChangesAsync();

                // Dodaj po 2 zadatka za svaki novi događaj
                var extraTasks = new List<MyTask>();
                foreach (var ev in extra)
                {
                    extraTasks.Add(new MyTask { EventId = ev.ID, Name = "Koordinacija volontera", Description = "Raspoređivanje i koordinacija volonterskih timova na terenu.", RequiredVolunteers = 5 });
                    extraTasks.Add(new MyTask { EventId = ev.ID, Name = "Podrška organizaciji", Description = "Pomoć pri postavljanju opreme, recepciji i komunikaciji s učesnicima.", RequiredVolunteers = 8 });
                    extraTasks.Add(new MyTask { EventId = ev.ID, Name = "Dokumentacija i media", Description = "Fotografisanje, vođenje evidencije i priprema izvještaja.", RequiredVolunteers = 3 });
                }
                await db.MyTasks.AddRangeAsync(extraTasks);
                await db.SaveChangesAsync();

                Console.WriteLine($"Dodano {extra.Count} dodatnih događaja za testiranje filtera.");
            }


            // ── EVENT LOCATIONS (koordinate za Google Maps) ──────────────────────
            if (!await db.EventLocations.AnyAsync())
            {
                var allEvents = await db.Events.ToListAsync();

                // Helper da pronađe event po imenu
                EventLocation? Loc(string eventName, string locName, string address,
                                   double lat, double lng, string? desc = null)
                {
                    var ev = allEvents.FirstOrDefault(e => e.Name == eventName);
                    if (ev == null) return null;
                    return new EventLocation
                    {
                        EventId = ev.ID,
                        Name = locName,
                        Address = address,
                        Latitude = lat,
                        Longitude = lng,
                        Description = desc
                    };
                }

                var locations = new List<EventLocation?>
                {
                    // ── ORIGINALNI DOGAĐAJI (ev1–ev8) ────────────────────────────

                    Loc("Čišćenje rijeke Bosne – Zenica",
                        "Obala rijeke Bosne – Kamberovića polje",
                        "Kamberovića polje, 72000 Zenica",
                        44.2038, 17.9078,
                        "Pristupna tačka za čišćenje obale Bosne u centru Zenice."),

                    Loc("Pružimo ruku starima – Sarajevo",
                        "Dom za stare 'Otoka'",
                        "Džemala Bijedića 185, 71000 Sarajevo",
                        43.8419, 18.3745,
                        "Dom za stare i iznemogle osobe na Otoci, Sarajevo."),

                    Loc("Zimska humanitarna akcija – Tuzla",
                        "Sportska hala Mejdan",
                        "Mejdan bb, 75000 Tuzla",
                        44.5344, 18.6753,
                        "Sportska hala Mejdan u centru Tuzle."),

                    Loc("Proljetna sadnja drveća – Sarajevo 2026",
                        "Trebević – polazna tačka žičare",
                        "Bistrik bb, 71000 Sarajevo",
                        43.8472, 18.4353,
                        "Polazna tačka žičare na Trebeviću, ulaz na stazu za sadnju."),

                    Loc("Volonteri za školu – Tuzla",
                        "OŠ 'Slavinovići'",
                        "Slavinovići bb, 75000 Tuzla",
                        44.5516, 18.6891,
                        "Osnovna škola Slavinovići u tuzlanskom naselju Slavinovići."),

                    Loc("Sarajevo Maraton Solidarnosti 2026",
                        "Baščaršija – startna linija",
                        "Baščaršija bb, 71000 Sarajevo",
                        43.8594, 18.4312,
                        "Start i cilj maratona na Baščaršiji, historijskom centru Sarajeva."),

                    Loc("Ljetni kamp za djecu bez roditeljske skrbi",
                        "Jablaničko jezero – Camping Jablanica",
                        "Jablanica bb, 88420 Jablanica",
                        43.6575, 17.7596,
                        "Obala Jablaničkog jezera, kamp prostor pored Konjica."),

                    Loc("Festival kulture i tradicije BiH – Mostar",
                        "Stari grad Mostar – Stara čaršija",
                        "Kujundžiluk bb, 88000 Mostar",
                        43.3376, 17.8128,
                        "Historijska čaršija u Starom gradu Mostara, pored Starog mosta."),

                    // ── NOVI DOGAĐAJI SARAJEVO ───────────────────────────────────

                    Loc("Akcija čišćenja Skenderije – Sarajevo",
                        "Park Skenderija",
                        "Terezije bb, 71000 Sarajevo",
                        43.8569, 18.4145,
                        "Park i rekreativna zona Skenderija u centru Sarajeva."),

                    Loc("Donacija krvi – Sarajevo Maj",
                        "Institut za transfuzijsku medicinu FBiH",
                        "Kranjčevićeva 12, 71000 Sarajevo",
                        43.8619, 18.4069,
                        "Institut za transfuzijsku medicinu, jedina ustanova za dobrovoljno davanje krvi u FBiH."),

                    Loc("Besplatne instrukcije – Sarajevo",
                        "Prirodno-matematički fakultet UNSA",
                        "Zmaja od Bosne 33-35, 71000 Sarajevo",
                        43.8577, 18.3966,
                        "PMF Sarajevo na Kampusu, ulaz s glavne ceste Zmaja od Bosne."),

                    Loc("Sadnja drveća Ilidža – Sarajevo",
                        "Ilidža – Butmir, zelena zona",
                        "Butmirska cesta bb, 71210 Ilidža",
                        43.8181, 18.2958,
                        "Degradirane površine uz Butmirsku cestu na Ilidži, blizu aerodroma."),

                    Loc("Humanitarni bazar – Sarajevo",
                        "Vijećnica Sarajevo",
                        "Obala Kulina bana 1, 71000 Sarajevo",
                        43.8591, 18.4366,
                        "Historijska zgrada Vijećnice na obali Miljacke, Baščaršija."),

                    Loc("Sportski dan za djecu – Sarajevo",
                        "Olimpijski stadion Koševo",
                        "Ferhadija 30, 71000 Sarajevo",
                        43.8698, 18.4027,
                        "Olimpijski stadion Asim Ferhatović Hase na Koševu."),

                    // ── NOVI DOGAĐAJI MOSTAR ─────────────────────────────────────

                    Loc("Čišćenje obale Neretve – Mostar",
                        "Obala Neretve – Bulevar",
                        "Bulevar narodne revolucije bb, 88000 Mostar",
                        43.3439, 17.8078,
                        "Lijeva obala Neretve uz Bulevar, centralni Mostar."),

                    Loc("Ljetna škola čitanja – Mostar",
                        "Gradska biblioteka Mostar",
                        "Kralja Tomislava 3, 88000 Mostar",
                        43.3464, 17.8086,
                        "Gradska biblioteka Mostar u centru grada."),

                    Loc("Donacija krvi – Mostar Juni",
                        "Klinička bolnica Mostar",
                        "Bijeli Brijeg bb, 88000 Mostar",
                        43.3358, 17.8244,
                        "Klinička bolnica Mostar na Bijelom Brijegu."),

                    // ── NOVI DOGAĐAJI TUZLA ──────────────────────────────────────

                    Loc("Zelena Tuzla – sadnja i uređenje parkova",
                        "Park Slana Banja",
                        "Slana Banja bb, 75000 Tuzla",
                        44.5338, 18.6717,
                        "Park Slana Banja, prirodno slatinasto jezero u centru Tuzle."),

                    Loc("Volonteri za starije – Tuzla",
                        "Centar za socijalni rad Tuzla",
                        "Albina Herljevića 2, 75000 Tuzla",
                        44.5384, 18.6722,
                        "Centar za socijalni rad Tuzlanskog kantona."),

                    Loc("Tuzlanski polumaraton solidarnosti",
                        "Trg slobode – startna linija",
                        "Trg slobode 1, 75000 Tuzla",
                        44.5384, 18.6762,
                        "Glavni gradski trg Tuzle, centralna tačka polumaratona."),

                    // ── NOVI DOGAĐAJI ZENICA ─────────────────────────────────────

                    Loc("Čišćenje rijeke Bosne – Zenica Proljeće",
                        "Kamberovića polje – obala Bosne",
                        "Kamberovića polje bb, 72000 Zenica",
                        44.2038, 17.9078,
                        "Ista lokacija kao i jesenska edicija – Kamberovića polje uz Bosnu."),

                    Loc("Edukativna radionica za djecu – Zenica",
                        "Dom kulture Zenica",
                        "Trg BiH 5, 72000 Zenica",
                        44.2028, 17.9075,
                        "Dom kulture Zenica na centralnom gradskom trgu."),

                    // ── NOVI DOGAĐAJI BANJA LUKA ─────────────────────────────────

                    Loc("Ekološki maraton – Banja Luka",
                        "Obala Vrbasa – Gradski park",
                        "Bulevar vojvode Živojina Mišića bb, 78000 Banja Luka",
                        44.7720, 17.1851,
                        "Gradski park uz obalu rijeke Vrbas, centralni dio Banje Luke."),

                    Loc("Kulturno veče – Banja Luka",
                        "Kastel tvrđava",
                        "Kastel bb, 78000 Banja Luka",
                        44.7752, 17.1908,
                        "Historijska tvrđava Kastel na obali Vrbasa u centru Banje Luke."),
                };

                var validLocations = locations.Where(l => l != null).Cast<EventLocation>().ToList();
                await db.EventLocations.AddRangeAsync(validLocations);
                await db.SaveChangesAsync();
                Console.WriteLine($"Seeded {validLocations.Count} event locations.");
            }

            Console.WriteLine("Seed completed successfully.");
        }

        // ── HELPERS ──────────────────────────────────────────────────────────────

        private static string HashPwd(string password, out string salt)
        {
            using var hmac = new HMACSHA512();
            salt = Convert.ToBase64String(hmac.Key);
            return Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(password)));
        }

        private static Volunteer MakeVolunteer(
            string firstName, string lastName, string email,
            string phone, string dob, string gender, string city, int roleId)
        {
            var hash = HashPwd("Volonter123!", out var salt);
            return new Volunteer
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PasswordHash = hash,
                PasswordSalt = salt,
                PhoneNumber = phone,
                DateOfBirth = DateTime.Parse(dob).ToUniversalTime(),
                Gender = gender,
                RoleId = roleId,
                DateOfRegistration = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                City = city,
                Country = "BiH"
            };
        }
    }
}