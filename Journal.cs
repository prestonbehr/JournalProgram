using System;
using System.Collections.Generic;
using System.IO;

class Journal
{
    public List<Entry> entries = new List<Entry>();


    public void AddEntry(Entry entry)
    {
        entries.Add(entry);
    }


    public void Display()
    {
        foreach (Entry entry in entries)
        {
            entry.Display();
            Console.WriteLine();
        }
    }


    public void Save(string filename)
    {
        StreamWriter writer = new StreamWriter(filename);

        foreach (Entry entry in entries)
        {
            writer.WriteLine(entry.SaveEntry());
        }

        writer.Close();
    }


    public void Load(string filename)
    {
        string[] lines = File.ReadAllLines(filename);

        entries.Clear();

        foreach (string line in lines)
        {
            string[] parts = line.Split('|');

            Entry entry = new Entry();

            entry._date = parts[0];
            entry._prompt = parts[1];
            entry._response = parts[2];

            entries.Add(entry);
        }
    }
}