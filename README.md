# Tax Calculator CLI

Simple command-line application for calculating net salary based on gross salary, including contributions, tax, and surtax.

---

## 📌 Features

- Input validation (only numeric values allowed)
- Progressive tax calculation
- Automatic surtax calculation
- Repeat calculations without restarting the app
- Clean and simple CLI interface
- Standalone executable support (.exe)

---

## 🧮 How It Works

The application calculates:

1. Contributions (based on a fixed rate)
2. Taxable base (gross - contributions)
3. Tax:
   - 0% below threshold
   - Lower rate up to a certain amount
   - Higher rate above threshold
4. Surtax (percentage of tax)
5. Final net salary
