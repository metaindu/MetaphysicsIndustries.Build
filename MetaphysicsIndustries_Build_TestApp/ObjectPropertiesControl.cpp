#include "StdAfx.h"
#include "ObjectPropertiesControl.h"



NAMESPACE_START;



void ObjectPropertiesControl::ObjectPropertiesControl_Load(Object^, EventArgs^)
{
	this->controllers = gcnew List<Control^>;
	this->labels = gcnew List<Label^>;
}

Object^ ObjectPropertiesControl::TheObject::get(void)
{
	return this->theobject;
}
void ObjectPropertiesControl::TheObject::set(Object^ o)
{
	if (this->theobject != o)
	{
		this->theobject = o;
		this->ResetPropertyControllers();
	}
}

void ObjectPropertiesControl::ResetPropertyControllers(void)
{
	this->MainPanel->Controls->Clear();
	this->controllers->Clear();
	this->labels->Clear();

	this->type = this->TheObject->GetType();
	this->properties = this->type->GetProperties();

	this->MainPanel->SuspendLayout();

	int				i;
	int				j;
	int				k;
	Label^			label;
	PropertyInfo^	pi;

	j = this->properties->Length;
	for (i = 0; i < j; i++)
	{

		pi = this->properties[i];
		label = gcnew Label;
		label->Text = pi->Name;
		label->Location = Point(3, 6 + 26 * i);

		this->MainPanel->Controls->Add(label);
		this->labels->Add(label);
		this->controllers->Add(label);
	}

	k = 0;
	for (i = 0; i < j; i++)
	{
		k = Math::Max(this->labels[i]->Right, k);
	}
	k += 6;

	for (i = 0; i < j; i++)
	{
		Type^		t;
		Control^	c;
		t = pi->PropertyType;
		if (t == String::typeid)
		{
			c = gcnew TextBox;
			c->Text = safe_cast<String^>(pi->GetValue(this->TheObject, nullptr));
		}
		else if (t == int::typeid)
		{
			NumericUpDown^	n;
			n = gcnew NumericUpDown;
			c = n;
			n->Value = (Decimal)(safe_cast<int>(pi->GetValue(this->TheObject, nullptr)));
		}
		else if (t == float::typeid)
		{
			NumericUpDown^	n;
			n = gcnew NumericUpDown;
			c = n;
			n->DecimalPlaces = 2;
			n->Value = (Decimal)(safe_cast<float>(pi->GetValue(this->TheObject, nullptr)));
		}
		else
		{
			TextBox^	tb;
			tb = gcnew TextBox;
			c = tb;
			c->Text = (pi->GetValue(this->TheObject, nullptr))->ToString();
			tb->ReadOnly = true;
		}
		c->Location = Point(k, 3 + 26 * i);

		this->controllers->Add(c);
		this->MainPanel->Controls->Add(c);

	}

	this->MainPanel->ResumeLayout(false);
	this->MainPanel->PerformLayout();
}

void ObjectPropertiesControl::ApplyButton_Click(Object^, EventArgs^)
{
}



NAMESPACE_END;



