using System;
using System.Collections.Generic;

namespace labelPrinting.Model
{
    [Serializable]
    public class LabelDocument
    {
       
        public List<LabelElement> Elements { get; set; } = new List<LabelElement>();
        public List<FormDataSourceEntry> DataSources { get; set; } = new List<FormDataSourceEntry>();
    }

    [Serializable]
    public class FormDataSourceEntry
    {
        public int FieldId { get; set; } // NEW
        public string Name { get; set; } = "";
        public string Value { get; set; } = "";
    }
}