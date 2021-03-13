using System;
using System.Collections.Generic;
using System.Text;
using MathNet.Numerics.Distributions;
using System.ComponentModel;
using System.Globalization;

namespace ProfileStudio
{
    public interface curve
    {
        double eval(double pt);
        double[] getSpec();
        void Invalidate();

    }
    public abstract class CachedCurve
    {
        public double[] cache;
        protected bool cache_valid;
        protected double runLength = 1.0;
        protected int size = 1024;
        public int Size
        {
            get { return size; }
            set { size = value; cache_valid = false; }
        }
        public double RunLength
        {
            get { return runLength; }
            set { runLength = value; cache_valid = false; }
        }
        public void Invalidate()
        {
            cache_valid = false;
        }
        public void reCache()
        {
            cache = new double[size];
            for (int i = 0; i < size; i++)
            {
                cache[i] = eval((double)i * ((double)runLength/(double)size));
            }
            cache_valid = true;
        }
        public double[] Cache
        {
            get
            {
                if (cache_valid) return cache;
                else { reCache(); return cache; }
            }
            set { }
        }
        public abstract double eval(double pt);
    }
    public class LinearBaseline : CachedCurve
    {
        private double m = 0;
        private double b = 0;

        public double M { get => m; set  { m = value; Invalidate(); } }
        public double B { get => b; set  { b = value; Invalidate();  } }

        public LinearBaseline(int m, int b) : base()
        {
            this.m = m;
            this.b = b;
        }

        public override double eval(double pt)
        {
            return m * pt + b;
        }
          public LinearBaseline(double m, double b)
        {
            this.m = m;
            this.b = b;
            cache_valid = false;
        }


    }
    public class Noise : CachedCurve
    {
        private double amplitude = 0;

        Random rnd;
        public Noise(double amplitude)
        {
            this.amplitude = amplitude;
            rnd = new Random();
        }

        public double Amplitude {
            get => this.amplitude ; 
            set {
                this.amplitude = value; 
                Invalidate(); }
        }

        public override double eval(double pt)
        {
            return rnd.NextDouble() * this.amplitude;
        }
    } 

    

    public class Peak
    {

        private string _name = "";
        public int Number
        {
            get
            {
                return 1 + parent.peaks.IndexOf(this);
            }
            set
            {
                parent.peaks.Remove(this);
                parent.peaks.Insert(value - 1, this);
            }
        }
        public string Name { get
            {
                if (_name == "")
                    return UIRetTime;
                else
                    return _name;
            } set { _name = value; } }
        public double AreaFraction
        {
            get {
                double sum = 0;
                foreach (Peak p in parent.peaks)
                {
                    sum += p.height;
                }
                return (height / sum);
            }
            set {
        
            }
        }
        public string UIRetTime
        {
            get
            {
                return Mode.ToString("F2");
            }
            set
            {
                try
                {
                    Mode = Double.Parse(value);
                }
                catch
                {
                }
            }
        }
        public String UIArea
        {
            get
            {
                return height.ToString("F2");
            }
            set
            {

                double.TryParse(value, out height);
            }
        }
    
        public string UIAreaPercent
        {
            get {

                return AreaFraction.ToString("P2"); }
            set { height = float.Parse(value); }
        }
        public bool inBounds(double f)
        {
            return Math.Abs(f - mean) < 3 * stdev;
        }
        public double mean = 0.5;
        public double height = 1;
        //public double stdev = 0.1;
        public double stdev
        {
            get
            {
                return mean / Math.Sqrt(tPlates);
            }
            set { }
        }
        public double skew = 0.0;
        public Profile parent = null;
        private int size = 1024;
        private double tPlates = 100;

        public double TPlates
        {
            get { return tPlates; }
            set { tPlates = value;
                stdev = mean / Math.Sqrt(tPlates);
                reCache();
            }
        }
        public double Mode
        {
            get { 
                int maxPos = 0;
                double maxHeight = 0;
                if (!cache_valid) reCache();
            for(int i = 0; i < cache.Length; i++)
                {
                    if(cache[i] > maxHeight)
                    {
                        maxPos = i;
                        maxHeight = cache[i];
                    }
                }
                return ((double)maxPos * runLength / (double)size);
            }
            set {
                mean = value;
                reCache();
                double diff = mean - Mode;
                mean = mean + diff;
            }
        }
        public int IntMode
        {
            get
            {
                reCache();
                int maxPos = 0;
                double maxHeight = 0;
                for (int i = 0; i < cache.Length; i++)
                {
                    if (cache[i] > maxHeight)
                    {
                        maxPos = i;
                        maxHeight = cache[i];
                    }
                }
                return maxPos;
            }
            set
            {

            }
        }

        public int Size
        {
            get { return size; }
            set { size = value; reCache(); }
        }
        private double runLength = 1;
        public double RunLength
        {
            get { return runLength;  }
            set { runLength = value; cache_valid = false; }
        }
        Normal dist;
        public Peak()
        {
            
        }
        public Peak(double rf, double height, double tplates, double skew, Profile parent)
        {
            this.mean = rf;
            this.height = height;
            this.TPlates = tplates;
            this.skew = skew;
            this.dist = new Normal(mean, stdev);
            this.parent = parent;

            
        }
        public double eval(double pt)
        {
            return 2 * Normal.PDF(mean, stdev, pt) * height * Normal.CDF(mean, stdev, pt * skew - (mean*(skew-1)));
        }
        private bool cache_valid = false;
        protected double[] cache;
        public void reCache()
        {
            cache = new double[size];
            for(int i=0; i<size; i++)
            {
                cache[i] = eval(((double)i * runLength) / ((double)size));
            }
            cache_valid = true;
        }
        public double[] Cache
        {
            get
            {
                if (cache_valid) return cache;
                else { reCache(); return cache; }
            }
            set { }
        }
        public void Invalidate()
        {
            cache_valid = false;
        }

    }

    public class PeakList : BindingList<Peak>
    {

    }
    /*
    public class ByRf : IComparer<Peak>
    {
        int IComparer<Peak>.Compare(Peak x, Peak y)
        {
            if (x.mean > y.mean)
                    return -1;
            if (x.mean > y.mean)
                return 1;
            else
                return 0;

        }
    }
    */
    public class Profile
    {
        public double[] spec;
        public List<Peak> peakList = new List<Peak>();
        public BindingList<Peak> peaks;
        public LinearBaseline baseline = new LinearBaseline(0, 0);
        public Noise noise = new Noise(0);
        public int size = 1024;
        protected double runLength =  1;
        public double RunLength
        {
            get
            {
                return runLength;
            }
            set
            {
                runLength = value;
                foreach(Peak p in peaks)
                {
                    p.RunLength = value;
                }
                baseline.RunLength = value;
                noise.RunLength = value;
            }
        }
        public Dictionary<int, Peak> peakModes = new Dictionary<int, Peak>();
        public void buildCache()
        {
            peakList.Sort((Peak x, Peak y) => x.mean.CompareTo(y.mean));
            peaks.ResetBindings();
            peakModes = new Dictionary<int, Peak>();
            double[] line = new double[size];
            for (int i = 0; i < size; i++) line[i] = 0;
            foreach(Peak p in peaks)
            {
                if (!peakModes.ContainsKey(p.IntMode))
                peakModes.Add(p.IntMode,p);
                double[] c = p.Cache;
                for (int i = 0; i < size; i++) line[i] += c[i];
            }
            double[] f = baseline.Cache;
            for (int i = 0; i < size; i++) line[i] += f[i];
            f = noise.Cache;
            for (int i = 0; i < size; i++) line[i] += f[i];

            this.spec = line;
        }
        public Profile(int size = 1024)
        {
            spec = new double[size];
            
            this.peaks = new BindingList<Peak>(peakList);
            
        }


    }
}
