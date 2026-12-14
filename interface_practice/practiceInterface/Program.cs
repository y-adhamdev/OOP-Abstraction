
// Explicit Interface Implementation
interface IPrinter
{
    void Start();
}

interface IScanner
{
    void Start();
}


class PrinterScanner: IPrinter, IScanner
{
    void IPrinter.Start()
    {
        System.Console.WriteLine("Printer started.");
    }

    void IScanner.Start()
    {
        System.Console.WriteLine("Scanner started.");
    }
}


class Program
{
    static void Main()
    {
        IPrinter printer = new PrinterScanner();
        IScanner scanner = new PrinterScanner();

        printer.Start();
        scanner.Start();

        // PrinterScanner device = new PrinterScanner();

        // IPrinter printer = device;
        // IScanner scanner = device;
        
        // printer.Start();
        // scanner.Start();

    }
}