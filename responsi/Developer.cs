namespace responsi
{
    public abstract class Developer
    {
        public string IdDev { get; set; }
        public string NamaDev { get; set; }
        public string NamaProyek { get; set; }
        public string StatusKontrak { get; set; }
        public int FiturSelesai { get; set; }
        public int JumlahBug { get; set; }
        public decimal BudgetProyek { get; set; }

        protected Developer(string idDev, string namaDev, string namaProyek, string statusKontrak, 
                          int fiturSelesai, int jumlahBug, decimal budgetProyek)
        {
            IdDev = idDev;
            NamaDev = namaDev;
            NamaProyek = namaProyek;
            StatusKontrak = statusKontrak;
            FiturSelesai = fiturSelesai;
            JumlahBug = jumlahBug;
            BudgetProyek = budgetProyek;
        }

        public abstract double CalculateSkor();
        public abstract decimal CalculateTotalGaji();

        public static Developer Create(string idDev, string namaDev, string namaProyek, string statusKontrak,
                                      int fiturSelesai, int jumlahBug, decimal budgetProyek)
        {
            if (statusKontrak.Equals("Full-time", StringComparison.OrdinalIgnoreCase))
            {
                return new FullTimeDeveloper(idDev, namaDev, namaProyek, statusKontrak, fiturSelesai, jumlahBug, budgetProyek);
            }
            else
            {
                return new FreelanceDeveloper(idDev, namaDev, namaProyek, statusKontrak, fiturSelesai, jumlahBug, budgetProyek);
            }
        }
    }
}
