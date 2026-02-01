using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FinancialAnalytic.Shared.Models.SideModels
{
    public class MCCCode
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        [JsonConstructor]
        public MCCCode(string code, string name, string description)
        {
            Code = code;
            Name = name;
            Description = description;
        }

        public override string ToString() => $"{Code} - {Description}";

        public static readonly MCCCode Grocery = new("5411", "Groceries", "Grocery Stores");
        public static readonly MCCCode Restaurants = new("5812", "Restaurants", "Eating Places");
        public static readonly MCCCode GasStations = new("5541", "Gas Stations", "Service Stations");
        public static readonly MCCCode Airlines = new("4511", "Airlines", "Airline Companies");
        public static readonly MCCCode CoffeeShops = new("5814", "Coffee Shops", "Coffee & Snack Shops");
        public static readonly MCCCode Cinema = new("7832", "Cinema", "Motion Picture Theaters");
        public static readonly MCCCode Nightclubs = new("5813", "Nightclubs", "Drinking Places (Alcoholic Beverages)");
        public static readonly MCCCode Subscriptions = new("4899", "Subscriptions", "Cable, Pay TV, Streaming Services");
        public static readonly MCCCode MobileApps = new("5735", "Mobile Apps", "Digital Goods - Google/Apple");
        public static readonly MCCCode FastFood = new("5814", "Fast Food", "Fast Food Restaurants");
        public static readonly MCCCode Retail = new("5310", "Retail", "Department Stores / General Retail");
        public static readonly MCCCode Pharmacy = new("5912", "Pharmacy", "Drug Stores and Pharmacies");
        public static readonly MCCCode Hospital = new("8062", "Hospital", "Hospitals");
        public static readonly MCCCode Doctors = new("8011", "Doctors", "Medical Services");
        public static readonly MCCCode PublicTransport = new("4111", "Public Transport", "Local/Suburban Transportation");
        public static readonly MCCCode Taxi = new("4121", "Taxi / Rideshare", "Taxi Cabs & Ride Services");
        public static readonly MCCCode Parking = new("7523", "Parking", "Automobile Parking Garages & Lots");
        public static readonly MCCCode Hotels = new("7011", "Hotels", "Hotels & Motels");
        public static readonly MCCCode Insurance = new("6300", "Insurance", "Insurance Sales & Underwriting");
        public static readonly MCCCode AutoRepair = new("7538", "Auto Repair", "Automotive Service Shops");
        public static readonly MCCCode CarWash = new("7542", "Car Wash", "Car Wash Services");
        public static readonly MCCCode MovieRental = new("7841", "Movie Rental", "Video Tape Rental Stores");
        public static readonly MCCCode BookStore = new("5942", "Ebook Purchase", "Book Stores (Including Digital)");
        public static readonly MCCCode Clothing = new("5651", "Clothing", "Family Clothing Stores");
        public static readonly MCCCode Furniture = new("5712", "Furniture", "Furniture & Home Furnishings");
        public static readonly MCCCode HairSalon = new("7230", "Hair Salon", "Barber & Beauty Shops");
        public static readonly MCCCode Spa = new("7298", "Spa Services", "Health & Beauty Spas");
        public static readonly MCCCode NailSalon = new("7232", "Nail Salon", "Manicure & Pedicure Services");
        public static readonly MCCCode PetStore = new("5995", "Pet Store", "Pet Shops & Supplies");
        public static readonly MCCCode VetClinic = new("0742", "Veterinary", "Veterinary Services");
        public static readonly MCCCode Garden = new("5261", "Garden Supplies", "Nurseries, Lawn, and Garden Supply Stores");
        public static readonly MCCCode Electronics = new("5732", "Electronics", "Electronics Stores");

        public static IEnumerable<MCCCode> All => new[]
        {
    Grocery,
    Restaurants,
    GasStations,
    Airlines,
    CoffeeShops,
    Cinema,
    Nightclubs,
    Subscriptions,
    MobileApps,
    FastFood,
    Retail,
    Pharmacy,
    Hospital,
    Doctors,
    PublicTransport,
    Taxi,
    Parking,
    Hotels,
    Insurance,
    AutoRepair,
    CarWash,
    MovieRental,
    BookStore,
    Clothing,
    Furniture,
    HairSalon,
    Spa,
    NailSalon,
    PetStore,
    VetClinic,
    Garden,
    Electronics
};


        public static MCCCode FromCode(string code) =>
            All.FirstOrDefault(m => m.Code == code) ?? new MCCCode(code, "Unknown", "Unknown");
    }
}
