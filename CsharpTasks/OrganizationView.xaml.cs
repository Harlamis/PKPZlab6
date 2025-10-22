using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CsharpTasks
{
    public class Organization : IComparable<Organization>
    {
        public string Name { get; set; }
        public int NumberOfEmployees { get; set; }
        public double SuccessRating { get; set; }

        public Organization(string name, int employees, double rating)
        {
            Name = name;
            NumberOfEmployees = employees;
            SuccessRating = rating;
        }

        public int CompareTo(Organization other)
        {
            if (other == null) return 1;
            return this.NumberOfEmployees.CompareTo(other.NumberOfEmployees);
        }

        public override string ToString()
        {
            return $"[{SuccessRating:F1} ★] {Name} ({NumberOfEmployees} employees)";
        }
    }

    public class SortByRatingComparer : IComparer<Organization>
    {
        public int Compare(Organization x, Organization y)
        {
            return y.SuccessRating.CompareTo(x.SuccessRating);
        }
    }

    public class MultiCriteriaComparer : IComparer<Organization>
    {
        public int Compare(Organization x, Organization y)
        {
            int ratingCompare = y.SuccessRating.CompareTo(x.SuccessRating);
            if (ratingCompare != 0)
            {
                return ratingCompare;
            }
            else
            {
                return x.NumberOfEmployees.CompareTo(y.NumberOfEmployees);
            }
        }
    }

    public class OrganizationRegistry : IEnumerable<Organization>
    {
        private List<Organization> organizations = new List<Organization>();

        public void Add(Organization org)
        {
            organizations.Add(org);
        }

        public void Sort(IComparer<Organization> comparer)
        {
            organizations.Sort(comparer);
        }

        public IEnumerator<Organization> GetEnumerator()
        {
            return organizations.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        public List<Organization> ToList()
        {
            return organizations;
        }
    }

    public partial class OrganizationView : UserControl
    {
        private OrganizationRegistry registry = new OrganizationRegistry();

        public OrganizationView()
        {
            InitializeComponent();
            PopulateData();
            RefreshSortedList();
        }

        private void PopulateData()
        {
            registry.Add(new Organization("Google", 150000, 9.8));
            registry.Add(new Organization("Meta", 80000, 8.5));
            registry.Add(new Organization("StartupA", 50, 6.2));
            registry.Add(new Organization("LegacyCorp", 2000, 7.1));
            registry.Add(new Organization("MidSize Inc.", 500, 8.5));
        }

        private void RefreshSortedList()
        {
            registry.Sort(new SortByRatingComparer());
            OrganizationListBox.ItemsSource = null;
            OrganizationListBox.ItemsSource = registry.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            // 1. Валідація даних
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Please enter a name.", "Validation Error");
                return;
            }

            if (!int.TryParse(TxtEmployees.Text, out int employees) || employees <= 0)
            {
                MessageBox.Show("Please enter a valid number of employees.", "Validation Error");
                return;
            }

            if (!double.TryParse(TxtRating.Text, out double rating) || rating < 1.0 || rating > 10.0)
            {
                MessageBox.Show("Please enter a rating between 1.0 and 10.0.", "Validation Error");
                return;
            }

            Organization newOrg = new Organization(TxtName.Text, employees, rating);
            registry.Add(newOrg);

            RefreshSortedList();

            TxtName.Clear();
            TxtEmployees.Clear();
            TxtRating.Clear();
        }
    }
}