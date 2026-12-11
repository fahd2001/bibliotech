using BibliothequeTP3.WinForms.Forms;
using BibliothequeTP3.Data.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Windows.Forms;

namespace BibliothequeTP3
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // On lance les migrations
            using (var context = new BibliothequeContext())
            {
                // Ca s'assure que la BD est creee pis que les tables sont la
                // Si ca chie au premier run c'est peut etre LocalDB qui est pas pret
                // Mais normalement Migrate() s'occupe de tout.
                try 
                {
                    context.Database.Migrate(); 
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Erreur Migration: " + ex.Message);
                }
            }

            Application.Run(new FormMenu());
        }
    }
}
