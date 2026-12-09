using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using DXS.PCE.FFB.FBD.Control;

namespace DXS.PCE.UndoRedo
{
    //class SmartObjectAction : Action
    //{
    //    private object newSmartGuidOnDal;
    //    private object oldSmartGuidOnDal;
    //    private object newSmartObject;
    //    private object oldsmartObject;
    //    private string propertyName;
    //    private string smartGuidPropertyName;


    //    public SmartObjectAction(object owner, string propertyName, object newSmartObject, object oldsmartObject, object newSmartGuidOnDal, object oldSmartGuidOnDal)
    //        : base(owner)
    //    {
    //        this.newSmartGuidOnDal = newSmartGuidOnDal;
    //        this.oldSmartGuidOnDal = oldSmartGuidOnDal;
    //        this.newSmartObject = newSmartObject;
    //        this.oldsmartObject = oldsmartObject;
    //        this.propertyName = propertyName;
    //    }

    //    public override void Undo()
    //    {
    //        PropertyDescriptorCollection c = TypeDescriptor.GetProperties(owner.GetType());
    //        PropertyDescriptor propertyDescriptorSmartObject = c.Find(propertyName, false);
    //        PropertyDescriptor propertyDescriptorSmartGuidOnDal = c.Find("SmartInstanceGuidOnDal", false);
    //        propertyDescriptorSmartObject.SetValue(owner, oldsmartObject);
    //        propertyDescriptorSmartGuidOnDal.SetValue(owner,oldSmartGuidOnDal);
    //    }

    //    public override void Redo()
    //    {
    //        PropertyDescriptorCollection c = TypeDescriptor.GetProperties(owner.GetType());
    //        PropertyDescriptor propertyDescriptorSmartObject = c.Find(propertyName, false);
    //        PropertyDescriptor propertyDescriptorSmartGuidOnDal = c.Find("SmartInstanceGuidOnDal", false);
    //        propertyDescriptorSmartObject.SetValue(owner, newSmartObject);
    //        //propertyDescriptorSmartGuidOnDal.SetValue(owner, newSmartGuidOnDal);
    //        if (owner is FbdFunctionBlock)
    //        {
    //            FbdFunctionBlock ownerAsfbdFunctionBlock = owner as FbdFunctionBlock;
    //            ownerAsfbdFunctionBlock.SmartInstanceGuidOnDal = (string)newSmartGuidOnDal;
    //        }
           
    //    }
    //}
}
