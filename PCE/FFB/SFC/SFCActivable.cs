using System;
using System.Collections.Generic;
using System.ComponentModel;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ElementaryValues;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.FFB.SFC
{
    [Serializable]
    public abstract class SFCActivable : SFCElement
    {
        public SFCActivable(SFC sfc) : base(sfc)
        {
        }

        [ReadOnly(true)]
        [DisplayName("Last Activation Duration")]
        public DateTime LastActivationTime { get; set; }

        [ReadOnly(true)]
        public TimeSpan ElapsedTime { get; set; }

        [ReadOnly(true)]
        [DisplayName("Total Activation Duration")]
        public TimeSpan TotalActivationTime { get; set; }

        public void Update(StructValue value)
        {
            try
            {
                string activeValue = value.StructValues[0].ToString().Trim().ToLower();
                Active = (activeValue == "false" || activeValue == "0") ? false : true;
//                value.StructValues["elapsedTime"].Value.

                var elapseTimeVal = value.StructValues[1].Value;
                if (elapseTimeVal is LiteralValue)
                {
                    string msg;
                    var lv = (LiteralValue) elapseTimeVal;
                    Builder.Parser.ParseElements.Expression resExp;

                    DataTypes.Depository.BlockDepository.Instance.ExpressionParser.ParseExpression(ParentBody,this.VariableManager,
                                                                                                   lv.Value, out msg,
                                                                                                   out resExp);
                    //bool parsed;
                    //Value.CreateSimpleValue();
                    if (resExp is Builder.Parser.ParseElements.Duration)
                    {
                        var dur = (Builder.Parser.ParseElements.Duration) resExp;
                        ElapsedTime = dur.Value.TimeSpan;
                    }
                }
                else if (elapseTimeVal is TimeOfDayValue)
                {
                    var elapseTimeTOD = (TimeOfDayValue)elapseTimeVal;
                    ElapsedTime = new TimeSpan((int)elapseTimeTOD.DayHour, (int)elapseTimeTOD.DayMin,
                                               (int)elapseTimeTOD.DaySecond,
                                               (int)(elapseTimeTOD.DaySecond * 1000));
                    int w = 3;
                    w++;
                    //    tv1 = resExp;
                }
                else if (elapseTimeVal is TIMEValue)
                {
                    var elapseTimeTOD = (TIMEValue)elapseTimeVal;
                    ElapsedTime = new TimeSpan((int)elapseTimeTOD.Day, (int)elapseTimeTOD.Hour,
                                               (int)elapseTimeTOD.Minutes, (int)elapseTimeTOD.Sec,
                                               (int)(elapseTimeTOD.MilliSec));
                    int w = 3;
                    w++;
                    //    tv1 = resExp;
                }

                var totalActivationTimeVal = value.StructValues[2].Value; //

                if (totalActivationTimeVal is TimeOfDayValue)
                {
                    var tv = (TimeOfDayValue) elapseTimeVal;
                    //ElapsedTime = new TimeSpan((int) tv.DayHour, (int) tv.DayMin, (int) tv.DaySecond,
                    //                           (int) (tv.DaySecond*1000));
                    TotalActivationTime = new TimeSpan((int) tv.DayHour, (int) tv.DayMin, (int) tv.DaySecond,
                                                       (int) (tv.DaySecond*1000));
                    //TimeSpan.from//TimeSpan.FromMilliseconds(Convert.ToDouble(value.StructValues["elapsedTime"].ToString()));
                    //TotalActivationTime =
                    //    TimeSpan.FromMilliseconds(Convert.ToDouble(value.StructValues["totalActivationTime"].ToString()));
                }
                else if (totalActivationTimeVal is LiteralValue)
                {
                    string msg;
                    var lv = (LiteralValue)totalActivationTimeVal;
                    Builder.Parser.ParseElements.Expression resExp;

                    DataTypes.Depository.BlockDepository.Instance.ExpressionParser.ParseExpression(ParentBody,this.VariableManager,
                                                                                                   lv.Value, out msg,
                                                                                                   out resExp);
                    //bool parsed;
                    //Value.CreateSimpleValue();
                    if (resExp is Builder.Parser.ParseElements.Duration)
                    {
                        var dur = (Builder.Parser.ParseElements.Duration) resExp;
                        TotalActivationTime = dur.Value.TimeSpan;
                    }
                }
                else if (totalActivationTimeVal is TIMEValue)
                {
                    var tv = (TIMEValue)elapseTimeVal;
                    //ElapsedTime = new TimeSpan((int) tv.DayHour, (int) tv.DayMin, (int) tv.DaySecond,
                    //                           (int) (tv.DaySecond*1000));
                    TotalActivationTime = new TimeSpan((int)tv.Day, (int)tv.Hour, (int)tv.Minutes, (int)tv.Sec,
                                                       (int)(tv.MilliSec));
                    //TimeSpan.from//TimeSpan.FromMilliseconds(Convert.ToDouble(value.StructValues["elapsedTime"].ToString()));
                    //TotalActivationTime =
                    //    TimeSpan.FromMilliseconds(Convert.ToDouble(value.StructValues["totalActivationTime"].ToString()));
                }//lastActivationTime
            
                    var dateTimeValue =
                        DateTimeValue.FromString(value.StructValues[3].ToString());
                    var datevalue = dateTimeValue.Date;
                    var timeValue = dateTimeValue.Time_of_day;

                    LastActivationTime =
                        new DateTime((int) datevalue.Year, (int) datevalue.Month, (int) datevalue.Day,
                                     (int) timeValue.DayHour, (int) timeValue.DayMin, ((int) timeValue.DaySecond),
                                     (int) ((timeValue.DaySecond*1000)%1000));
                
            }
            catch (Exception e)
            {
        //        MainManager.WriteError("Updating SFCActivable: " + e.Message);
            }
        }

        public override void AttachTo(SFCLDElement newParent, List<int> newlyAddedIDs, List<string> newlyAddedNames)
        {
            base.AttachTo(newParent,newlyAddedIDs, newlyAddedNames);            
            var relatedVar = newParent.VariableManager.ImplicitLocalVars.AddVariable(Name, TypeManager.SFC_VARIABLE_TYPE);
            relatedVar.Browsable = true;//false;
        }
    }
}