# Monthly Payment Calculator

The Baker Monthly Payment Calculator is an ASP.NET MVC web application with a C# backend that helps users estimate car loan monthly payments based on purchase price, annual interest rate, and loan duration. The application follows the MVC design pattern, uses strong server-side validation, and presents results through a responsive, single-page Bootstrap interface.

## Project Objectives
- Develop an ASP.NET MVC single-page web application
- Implement backend business logic using C#
- Apply the MVC design pattern with a dedicated calculation model
- Create a responsive and user-friendly interface using Bootstrap

## Features
- Single-page loan payment calculator
- Input fields:
  - Purchase price
  - Yearly interest rate
  - Number of years
- Monthly payment output formatted as currency
- Input validation rules:
  - Price must be greater than 0
  - Interest rate must be a floating-point value between 0 and 20
  - Loan length must be an integer between 1 and 7 (inclusive)
- Validation error messages displayed clearly in red
- **Calculate** button computes the monthly payment
- **Clear** button resets the page to its original state

## Backend Logic
- Written entirely in **C#**
- Converts yearly interest rate to a monthly rate
- Converts loan duration in years to total months
- Uses a dedicated Model class to encapsulate the monthly payment formula
- Ensures calculations are only performed when inputs are valid

## Tech Stack
- **Framework:** ASP.NET MVC
- **Language:** C#
- **Frontend:** Razor Views, Bootstrap, CSS
- **Architecture:** MVC (Model–View–Controller)
- **Validation:** Server-side validation with strongly typed models

## Responsive UI Design
- Horizontal form layout for small, medium, and large screens
- Vertical form layout for extra-small screens
- Styled Jumbotron header with Font Awesome icon
- Custom color theme for headers and buttons
- Clean, accessible UI with emphasis on usability

