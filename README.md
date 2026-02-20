Able-Ease — Database Systems Project

📌 Project Overview

Able-Ease is a web-based management platform designed to support individuals with disabilities by providing a centralized digital system that manages personal, medical, educational, financial, and employment-related information.

The system connects three main stakeholders:

Patients (Persons with Disabilities)

Caregivers (Therapists / Teachers)

Organizations (Institutions or Donors)

All system activities are monitored and managed under administrator supervision.

The goal of Able-Ease is to improve coordination, transparency, accessibility, and empowerment by organizing services and communication within a single platform.

🎯 System Objectives

Able-Ease aims to:

Centralize patient medical and educational records.

Improve communication between users.

Support employment and training opportunities.

Manage financial aid programs and payments.

Provide administrative monitoring and reporting.

👤 System Users and Privileges
1. Patient

Represents individuals with disabilities using the platform.

Functionalities

Register and login.

Manage personal profile and disability information.

View medical history and progress reports.

Apply for jobs, training programs, or financial aid.

Track application status.

View payment and financial aid history.

Communicate with caregivers or organizations.

Manage account settings and passwords.

2. Caregiver (Therapist / Teacher)

Supervises patients throughout programs or therapy sessions.

Functionalities

Register and login.

Manage caregiver profile.

View assigned patients and their records.

Add medical updates and session notes.

Record progress reports.

View schedules.

Send reminders or messages.

Manage account settings.

3. Organization

Institutions or donors offering opportunities and support.

Functionalities

Register and login.

Manage organization profile.

Post job, training, or financial aid programs.

Review and manage applications.

Approve or reject applicants.

Record support delivery.

Communicate with users.

Manage account settings.

4. Administrator (Admin)
Functionalities

Manage all system users.

Approve registrations and verify roles.

Maintain reference data (disability types, therapy types, etc.).

Assign admin privileges.

Generate global system reports.

Handle complaints and feedback.

Reset user passwords.

🧩 Entity Description
Entity	Description
User	Superclass containing authentication and role information
Patient	Subclass representing persons with disabilities
Caregiver	Subclass supervising patients
Organization	Subclass offering services and programs
MedicalInfo	Patient medical records
Program	Therapy, education, or training programs
FinancialAid	Financial support programs
Payment	Tracks fees or aid payments
Message	Communication between users
Report	Progress reports written by caregivers
Disability	Disability classifications
🔗 Relationships Overview
Patient Relationships

Patient → Program (Many-to-One)
Each patient participates in one program.

Patient → MedicalInfo (One-to-Many)
A patient may have multiple medical records.

Patient → FinancialAid (One-to-Many)
Patients may receive multiple financial aids.

Patient → Caregiver (Many-to-One)
Each patient has one caregiver.

Patient → Organization (Many-to-One)
Patients belong to one organization.

Patient → Report (One-to-Many)

Patient → Disability (Many-to-Many)

Program Relationships

Program → Organization (Many-to-One)

Program → Report (One-to-Many)

Financial Aid Relationships

FinancialAid → Organization (Many-to-One)

FinancialAid → Payment (One-to-One)

Caregiver Relationships

Caregiver → Organization (Many-to-One)

Caregiver → Report (One-to-Many)

Payment Relationships

Payment → Patient (Many-to-One)

Assumption: If a patient participates in a program, a payment record must exist even if the amount equals zero.

Messaging Relationship

User → Message (One-to-Many)

Each user can send or receive multiple messages.

📄 Project Description Summary

Able-Ease provides an integrated digital ecosystem that connects healthcare supervision, training opportunities, financial aid distribution, and communication services into a unified database system designed to improve accessibility and management efficiency.
