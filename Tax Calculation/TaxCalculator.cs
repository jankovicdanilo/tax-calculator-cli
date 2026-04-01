namespace Tax_Calculation
{
    internal class TaxCalculator
    {
        decimal grossSalary;
        decimal totalContributionRate = 0.155m;
        decimal taxFreeThreshold = 700m;
        decimal higherRateThreshold = 1000m;
        decimal lowerTaxRate = 0.09m;
        decimal higherTaxRate = 0.15m;
        decimal surtaxRate = 0.15m;

        public void Run()
        {
            bool continueRunning = true;

            while (continueRunning)
            {
                while (true)
                {
                    Console.Write("Gross salary: ");

                    string? input = Console.ReadLine();

                    if (!decimal.TryParse(input, out grossSalary))
                    {
                        Console.WriteLine("Invalid input. Please enter a number.");
                        continue;
                    }

                    if (grossSalary <= 0)
                    {
                        Console.WriteLine("Salary must be greater than 0.");
                        continue;
                    }

                    break;
                }

                decimal contributions = grossSalary * totalContributionRate;
                decimal taxableBase = grossSalary - contributions;

                decimal tax;

                if (taxableBase <= taxFreeThreshold)
                {
                    tax = 0;
                    Console.WriteLine("Tax rate: 0");
                }
                else if (taxableBase <= higherRateThreshold)
                {
                    tax = (taxableBase - taxFreeThreshold) * lowerTaxRate;
                    Console.WriteLine("Tax rate: " + lowerTaxRate);
                }
                else
                {
                    tax = (higherRateThreshold - taxFreeThreshold) * lowerTaxRate +
                          (taxableBase - higherRateThreshold) * higherTaxRate;
                    Console.WriteLine("Tax rate: " + higherTaxRate);
                }

                decimal surtax = tax * surtaxRate;
                decimal netSalary = grossSalary - contributions - tax - surtax;

                Console.WriteLine("Net salary: " + Math.Round(netSalary, 2));
                //Console.WriteLine("Taxable base: " + taxableBase);
                Console.WriteLine("Tax: " + Math.Round(tax));
                //Console.WriteLine("Contributions: " + contributions);

                string answer;

                do
                {
                    Console.WriteLine("Do you want to calculate again? (y/n)");
                    answer = (Console.ReadLine() ?? "").ToLower();

                    if (answer != "y" && answer != "n")
                    {
                        Console.WriteLine("Please enter only 'y' or 'n'.\n");
                    }

                } while (answer != "y" && answer != "n");

                if (answer == "n")
                {
                    continueRunning = false;
                }
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}