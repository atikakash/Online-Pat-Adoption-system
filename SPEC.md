# Online Pet Adoption System - Specification Document

## 1. Project Overview

**Project Name:** Online Pet Adoption System  
**Technology:** C# (.NET 8.0 / ASP.NET Core MVC), SQL Server, Entity Framework Core  
**Purpose:** A full-featured Online Pet Adoption System enabling users to browse pets, submit adoption requests, and manage pet listings with role-based access control.

---

## 2. User Roles

### 2.1 Admin
- Manage all pets (CRUD)
- Manage all users
- Approve/reject adoption requests
- Manage categories
- View system reports/dashboard

### 2.2 Shelter (Pet Owner)
- Register and login
- Add pets for adoption
- Update/delete pet details
- Upload pet images
- View and manage adoption requests for own pets
- Accept or reject requests

### 2.3 Adopter (User)
- Register and login
- Browse available pets
- Search/filter pets
- View pet details
- Submit adoption requests
- Track adoption request status
- Save favorite pets

---

## 3. Database Schema

### 3.1 Users Table
| Column | Type | Description |
|--------|------|-------------|
| Id | string (GUID) | Primary key |
| Name | string | Full name |
| Email | string | Email address |
| PasswordHash | string | Hashed password |
| Role | string | Admin/Shelter/Adopter |
| Phone | string | Phone number |
| Address | string | Address |
| CreatedAt | DateTime | Registration date |

### 3.2 Categories Table
| Column | Type | Description |
|--------|------|-------------|
| CategoryId | int | Primary key |
| CategoryName | string | Category name |
| Description | string | Category description |
| Icon | string | Icon class |

### 3.3 Pets Table
| Column | Type | Description |
|--------|------|-------------|
| PetId | int | Primary key |
| PetName | string | Pet name |
| CategoryId | int | Foreign key |
| Breed | string | Breed |
| Age | int | Age in months |
| Gender | string | Male/Female |
| Description | string | Pet description |
| ImagePath | string | Primary image path |
| AdditionalImages | string | JSON array of additional images |
| VaccinationStatus | string | Vaccinated/Not vaccinated |
| Location | string | Location |
| OwnerId | string | Foreign key to Users |
| Status | string | Available/Adopted/Pending |
| CreatedAt | DateTime | Creation date |

### 3.4 AdoptionRequests Table
| Column | Type | Description |
|--------|------|-------------|
| RequestId | int | Primary key |
| PetId | int | Foreign key |
| UserId | string | Foreign key |
| FullName | string | Applicant full name |
| Address | string | Applicant address |
| Phone | string | Phone number |
| LivingSituation | string | House/Apartment/Other |
| HasPreviousPetExperience | bool | Previous experience |
| ReasonForAdoption | string | Reason |
| Status | string | Pending/Approved/Rejected |
| RequestDate | DateTime | Application date |
| ResponseDate | DateTime | Response date |
| AdminNotes | string | Notes from admin |

### 3.5 Favorites Table
| Column | Type | Description |
|--------|------|-------------|
| FavoriteId | int | Primary key |
| UserId | string | Foreign key |
| PetId | int | Foreign key |
| CreatedAt | DateTime | Date added |

---

## 4. UI/UX Design Specification

### 4.1 Color Palette
- **Primary:** #6C63FF (Purple)
- **Secondary:** #FF6B6B (Coral)
- **Accent:** #4ECDC4 (Teal)
- **Background:** #F8F9FA (Light gray)
- **Card Background:** #FFFFFF
- **Text Primary:** #2D3436
- **Text Secondary:** #636E72
- **Success:** #00B894
- **Warning:** #FDCB6E
- **Danger:** #E17055

### 4.2 Typography
- **Font Family:** 'Poppins', sans-serif
- **Headings:** 600 weight
- **Body:** 400 weight
- **H1:** 2.5rem
- **H2:** 2rem
- **H3:** 1.5rem

### 4.3 Layout Structure
- **Header:** Fixed top navigation with logo, menu, user menu
- **Hero Section:** Full-width with search bar
- **Content:** Container with max-width 1200px
- **Footer:** Dark with links and social icons

### 4.4 Component Styles
- **Cards:** White background, rounded corners (12px), subtle shadow, hover lift animation
- **Buttons:** Rounded (8px), gradient backgrounds, smooth transitions
- **Forms:** Floating labels, validation states
- **Badges:** Rounded pills for status indicators

### 4.5 Animations
- **Page Load:** Fade-in with slight upward movement
- **Card Hover:** Transform scale(1.02), shadow increase
- **Button Hover:** Background color shift, slight scale
- **Modal:** Fade + scale animation

### 4.6 Responsive Breakpoints
- **Mobile:** < 576px
- **Tablet:** 576px - 992px
- **Desktop:** > 992px

---

## 5. Main Modules

### 5.1 Authentication Module
- Login with email/password
- Registration with role selection
- Password hashing using bcrypt
- Role-based authorization
- Logout functionality

### 5.2 Pet Management Module
- Create/Edit/Delete pets (Admin/Shelter)
- Image upload with unique filenames
- Set pet status (Available/Adopted)
- Category assignment

### 5.3 Pet Browsing Module
- Grid display of available pets
- Filter by category, breed, age, location
- Search by name/breed
- Pagination
- Pet detail view with image gallery

### 5.4 Adoption Request Module
- Submit adoption application
- View request status
- Admin/Shelter can approve/reject
- Email notifications (optional)

### 5.5 Dashboard Module
**Admin Dashboard:**
- Statistics cards (total pets, users, requests, adoptions)
- Recent requests table
- Quick actions

**Shelter Dashboard:**
- My pets list
- Incoming requests
- Approval actions

**User Dashboard:**
- My adoption requests
- Favorites list
- Request status tracking

### 5.6 Favorites Module
- Add/remove pets from favorites
- View favorites list
- Persist across sessions

---

## 6. Technical Architecture

### 6.1 Project Structure
```
OnlinePetAdoption/
├── Controllers/
│   ├── AccountController.cs
│   ├── HomeController.cs
│   ├── PetsController.cs
│   ├── AdoptionController.cs
│   ├── CategoriesController.cs
│   └── DashboardController.cs
├── Models/
│   ├── ApplicationUser.cs
│   ├── Pet.cs
│   ├── Category.cs
│   ├── AdoptionRequest.cs
│   ├── Favorite.cs
│   └── ViewModels/
├── Views/
│   ├── Shared/
│   ├── Home/
│   ├── Account/
│   ├── Pets/
│   ├── Adoption/
│   └── Dashboard/
├── Data/
│   └── ApplicationDbContext.cs
├── Services/
│   ├── IPetService.cs
│   └── PetService.cs
└── wwwroot/
    └── css/
    └── js/
    └── images/
```

### 6.2 Security
- Password hashing with BCrypt
- Anti-forgery tokens
- Input validation
- Role-based authorization
- SQL injection prevention via EF Core

---

## 7. Acceptance Criteria

1. ✅ Users can register with different roles
2. ✅ Login/logout works correctly
3. ✅ Admin can manage all users and pets
4. ✅ Shelter can add and manage their pets
5. ✅ Users can browse and search pets
6. ✅ Adoption requests can be submitted and tracked
7. ✅ Admin/Shelter can approve/reject requests
8. ✅ UI is modern, responsive, and user-friendly
9. ✅ Dashboard shows relevant statistics
10. ✅ Application builds without errors
