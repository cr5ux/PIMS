using Microsoft.AspNetCore.Identity;
using Patient_IMS.Data;
using Patient_IMS.Models;
using System.Collections.Generic;

namespace PIMS.Repository
{
    public class MedicalProfessionalRepository
    {
        DataContext context = new DataContext();
        public UserManager<IdentityUser> userManager { get; set; }

     
        //find medical professional name with username or id or as such
        public List<MedicalProfessionals> NameFromId(string id)
        {
            List<MedicalProfessionals> medp = new List<MedicalProfessionals>();

            var medprof = from mm in context.MedicalProfessionals
                          where mm.Id == id
                          select new { mm.FullName };

            foreach (var med in medprof)
            {
                MedicalProfessionals medicalProfessionals = new MedicalProfessionals();

                medicalProfessionals.FullName = med.FullName;

                medp.Add(medicalProfessionals);
            }


            return medp;


        }

        public async Task<List<IdentityUser>> Inrole(string role)
        {
            IdentityUser user;

            return (List<IdentityUser>)await userManager.GetUsersInRoleAsync(role);


        }



        public List<MedicalProfessionals> MedProfessionalSpeciality(string speciality)
        {
          var Med = context.MedicalProfessionals.Where(x => String.Equals(x.Speciality, speciality)).ToList();

               return Med;


        }
    }
}
