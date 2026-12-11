# Aspenhealth

### setup
- update the connectionString in Aspenhealth.DbMigrator/appsettings.json
- update the connectionString in Aspenhealth.Host/appsettings.json
- run Aspenhealth.DbMigrator project
  or
- change directory to Aspenhealth.EntityframeworkCore
  - dotnet ef database update

- start up host project
- npm install && npm run dev on web project


--
## self written
- base project scaffold, dtos, core logic flow.

## AI disclosure
- entire frontend

- ask ai to go to github to find a recommended vue boilerplate, scaffold it into Aspenhealth.Web,
Build a simple bill calculator, the backend repo is already there.
It should take in patient age, chas card tier, is HSG enrolled, medisave balance,
then it should allow selection of diagnosis which is the condition and prescription/drug link to the diagnosis.

- Research CHAS and the Healthier SG Chronic Tier, and check my logic, especially the calculation.
- Two CDMP conditions, or one with a complication, is a complex visit. A complication on an acute condition does not count.
- A worked example (Orange, hypertension and flu) that the engine must match.
- Add a Public Assistance card that pays everything CHAS-eligible.
- now i will need you to implement the vaccination as well. for the frontend have another section below Diagnosis and prescription
these are some examples
chronic + vaccine
Bill Item Clinic Charge Your Subsidy (MG + CHAS Blue, HSG-Enrolled) Net Payable
Flu Vaccination (NAIS-recommended) $45.00 -$45.00 (100% subsidised under HSG) $0.00
GP Consultation + HbA1c Blood Test $70.00 -$70.00 (covered under $85/visit Simple cap) $0.00
3-Month Diabetes Meds (on HSG Medication List, e.g., Metformin + Empagliflozin) $80.00 -$65.00 (81.25% subsidy, no dollar cap) $15.00
Total Bill $195.00 -$180.00 $15.00

complex
Bill Item Clinic Charge Your Subsidy (MG + CHAS Blue, HSG-Enrolled) Net Payable
Flu Vaccination $45.00 -$45.00 (100% subsidised under HSG) $0.00
GP Consultation + Blood/Urine Tests $85.00 -$85.00 (covered under $130/visit Complex cap) $0.00
3-Month Chronic Meds (on HSG Medication List) $180.00 -$146.25 (81.25% subsidy, no dollar cap) $33.75
Total Bill $310.00 -$276.25 $33.75
	