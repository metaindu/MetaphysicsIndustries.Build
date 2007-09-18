#include "StdAfx.h"
#include "MetaphysicsIndustries_Build_TestAppForm.h"
#include "DiamondControl_TestForm.h"

using namespace MetaphysicsIndustries;
using namespace MetaphysicsIndustries::Build;
using System::Type;


NAMESPACE_START;


//value struct TestStructA
//{
//	int	x;
//	int	y;
//};
//value struct TestStructB
//{
//	float	f;
//	String^	s;
//};
//value struct TestStructC
//{
//	TestStructA	a;
//	bool		b;
//};
//value struct TestStructD
//{
//	Object^	o;
//};
//
//ref class TestClassA
//{
//	int	i;
//};
//
//value struct TestStructE
//{
//	int	i;
//};

//ref class TestClassB : TestStructE
//{
//	int j;
//};
//
//value struct TestStructF : TestClassA
//{
//	int	j;
//};
//
//value struct TestStructG : TestStructE
//{
//	int	j;
//};

//ref struct TestClassC
//{
//	int			i;
//	int^		j;
//
//	TestClassA	a;
//	TestClassC^	c;
//};

void MetaphysicsIndustries_Build_TestAppForm::MetaphysicsIndustries_Build_TestAppForm_Load(Object^, EventArgs^)
{
	//this->TheControl = gcnew ObjectPropertiesControl;
	//this->TheControl->TheObject = gcnew Class;

	Project^	p;

	if (true)
	{
		p = gcnew Project;
		p->Name = "TheProject";

		Namespace^	n;
		n = gcnew Namespace;
		n->Name = "TheNamespace";
		n->ParentNamespace = gcnew Namespace;
		n->ParentNamespace->Name = "MetaphysicsIndustries";
		n->ParentNamespace->ParentNamespace = p->GlobalNamespace;

		Class^	c;
		c = gcnew Class;
		c->ParentNamespace = n;

		//c->ParentProject = p;
		c->Name = "TheClass";
		c->Description = "A class < & > containing information about an automator, an object that   implements one of a class's interfaces.";

		Constructor^	cc;
		cc = gcnew Constructor;
		//cc->Name = c->Name;
		cc->ParentClass = c;
		c->Constructors->Add(cc);

		c->StaticConstructor = gcnew StaticConstructor;

		Parameter^	pa;
		cc = gcnew Constructor;
		//cc->Name = c->Name;
		pa = gcnew Parameter;
		pa->Type = SystemType::GetSystemType(String::typeid);
		pa->Name = "thestring";
		cc->ParentClass = c;
		cc->Parameters->Add(pa);
		c->Constructors->Add(cc);

		Destructor^	dd;
		dd = gcnew Destructor;
		//dd->Name = "~" + c->Name;
		c->Destructor = dd;

		Method^	m;
		m = gcnew Method;
		m->Name = "TheMethod";
		c->Methods->Add(m);

		Property^	pr;
		pr = gcnew Property;
		pr->Name = "TheProperty";
		pr->PropertyType = SystemType::GetSystemType(String::typeid);
		c->Properties->Add(pr);
		pr->GetAccessor = gcnew PropertyAccessor;
		pr->SetAccessor = gcnew PropertyAccessor;

		Event^	ev;
		ev = gcnew Event;
		ev->Name = "TheEvent";
		c->Events->Add(ev);
		ev->AddAccessor = gcnew EventAccessor;
		ev->RemoveAccessor = gcnew EventAccessor;
		ev->RaiseAccessor = gcnew EventAccessor;

		Field^	f;
		f = gcnew Field;
		f->FieldType = SystemType::GetSystemType(String::typeid);//gcnew ValueClassType(int::typeid);
		f->Name = "TheField";
		c->Fields->Add(f);

		//c->GenerateCode();

		//String^	s;
		//s = c->Header->Text + "\n\n" + c->Source->Text;
		//s = s->Replace("\n", "\r\n");
		//this->textBox1->Text = s;
	}

	//Serializer^		ser;

	//ObjectGraph^	g;

	if (false)
	{
		//int i = 2;
		//int j = 7;
		//Object^ o1 = i;
		//Object^ o2 = j;
		//Object^ o3 = i;
		//i = 3;
		//Object^ o4 = i;

		//if (o1 == o2) { MessageBox::Show("1"); }
		//if (o1 == o3) { MessageBox::Show("2"); }
		//if (o1 == o4) { MessageBox::Show("3"); }
		//if (o3 == o4) { MessageBox::Show("4"); }

		//if (o1->Equals(o2)) { MessageBox::Show("5"); }
		//if (o1->Equals(o3)) { MessageBox::Show("6"); }	//true
		//if (o1->Equals(o4)) { MessageBox::Show("7"); }
		//if (o3->Equals(o4)) { MessageBox::Show("8"); }

		//TestStructA	aa;
		//TestStructB	bb;
		//TestStructC	cc;

		//aa.x = 2;
		//aa.y = 7;

		//bb.f = 1.5f;
		//bb.s = "qwerty";

		//cc.a.x = 4;
		//cc.a.y = 2;
		//cc.b = true;

		//Object^	o5;
		//Object^	o6;
		//Object^	o7;

		//o5 = aa;
		//o6 = bb;
		//o7 = cc;

		//if (o1 == aa.x) { MessageBox::Show("9"); }
		//if (o1->Equals(aa.x)) { MessageBox::Show("10"); }	//true
		//if (o1->Equals(aa)) { MessageBox::Show("11"); }
		//if (aa.Equals(bb)) { MessageBox::Show("12"); }
		//if (aa.Equals(cc.a)) { MessageBox::Show("13"); }
		//cc.a = aa;
		//if (aa.Equals(cc.a)) { MessageBox::Show("14"); }	//true

		//TestStructB	bb2;
		//bb2.f = bb.f;
		//bb2.s = "qwerty";

		//if (bb.Equals(bb2)) { MessageBox::Show("15"); }

		//TestStructD	dd1;
		//TestStructD	dd2;
		//TestStructD	dd3;
		//Field^		ff;

		//ff = gcnew Field;
		//ff->Name = "zxcv";
		//dd1.o = ff;
		//ff = gcnew Field;
		//ff->Name = "zxcv";
		//dd2.o = ff;
		//dd3.o = dd1.o;

		//if (dd1.Equals(dd2)) { MessageBox::Show("16"); }
		//if (dd1.Equals(dd3)) { MessageBox::Show("17"); }
		//if (dd2.Equals(dd3)) { MessageBox::Show("18"); }
		//if (dd1.o->Equals(dd3.o)) { MessageBox::Show("19"); }
	}

	if (false)
	{
		//TestClassC^	cc;
		//cc = gcnew TestClassC;

		//System::Type^	t;
		//System::Type^	t2;
		//Object^	o;
		//t = cc->GetType();
		//FieldInfo^	fi;

		//fi = t->GetField("i");
		//t2 = fi->FieldType;
		//o = fi->GetValue(cc);
		//if (o) t2 = o->GetType(); else t2 = nullptr;

		//fi = t->GetField("j");
		//t2 = fi->FieldType;
		//o = fi->GetValue(cc);
		//if (o) t2 = o->GetType(); else t2 = nullptr;

		//fi = t->GetField("a");
		//t2 = fi->FieldType;
		//o = fi->GetValue(cc);
		//if (o) t2 = o->GetType(); else t2 = nullptr;

		//fi = t->GetField("c");
		//t2 = fi->FieldType;
		//o = fi->GetValue(cc);
		//if (o) t2 = o->GetType(); else t2 = nullptr;

	}

	if (false)
	{
		////g = ser->ConstructObjectGraph(p);
		//String^	data;
		////data = Serializer::UnMakeHex("005B004D00650074006100700068007900730069006300730049006E00640075007300740072006900650073002E004200750069006C0064005D004E0061006D006500730070006100630065");
		//data = ser->Serialize(p);

		////IO::FileStream^	fs = IO::File::Open("SerializationTest" + Environment::TickCount.ToString() + ".xml", IO::FileMode::OpenOrCreate);
		////p->Serialize(fs);
		////fs->Close();
		////delete fs;

		////this->Close();

		////TypeSelectionForm^	ff;
		////ff = gcnew TypeSelectionForm();
		////ff->TheProject = p;
		////ff->ShowDialog(this);
		////this->Close();
	}

	if (true)
	{
		MetaphysicsIndustries::Build::TypeSelectionForm^	f;
		f = gcnew MetaphysicsIndustries::Build::TypeSelectionForm();

		Set<Build::Type^>^	projectTypes = gcnew Set<Build::Type^>();
		Queue<Namespace^>^	q = gcnew Queue<Namespace^>();

		q->Enqueue(p->GlobalNamespace);
		while (q->Count > 0)
		{
			Namespace^	n = q->Dequeue();
			for each (Build::Type^ t in n->Types)
			{
				projectTypes->Add(t);
			}
			for each (Namespace^ ns in n->Namespaces)
			{
				q->Enqueue(ns);
			}
		}

		f->ProjectTypes = projectTypes;

		if (f->ShowDialog(this) == System::Windows::Forms::DialogResult::OK)
		{
			Build::Type^	type = f->Result;
			if (type)
			{
				MessageBox::Show(this, type->NamespaceName + "::" + type->Name);
			}
		}
	}
}

ObjectPropertiesControl^ MetaphysicsIndustries_Build_TestAppForm::TheControl::get(void)
{
	return this->thecontrol;
}
void MetaphysicsIndustries_Build_TestAppForm::TheControl::set(ObjectPropertiesControl^ opc)
{
	if (this->thecontrol != opc)
	{
		this->thecontrol = opc;
		if (opc)
		{
			this->SuspendLayout();

			this->Controls->Add(opc);

			opc->Dock = System::Windows::Forms::DockStyle::Fill;
			opc->Location = System::Drawing::Point(0, 0);
			opc->Name = L"TheControl";
			opc->Size = System::Drawing::Size(292, 273);
			opc->TabIndex = 0;
			opc->Visible = true;

			this->MinimumSize = opc->Size;

			this->ResumeLayout(false);
			this->PerformLayout();
		}
	}
}

System::Void MetaphysicsIndustries_Build_TestAppForm::textBox1_DoubleClick(System::Object^  sender, System::EventArgs^  e)
{
	(gcnew DiamondControl_TestForm())->ShowDialog(this);
}



NAMESPACE_END;