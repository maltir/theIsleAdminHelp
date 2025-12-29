using System;
using System.Collections.Generic;
using System.Text;
using TheIsleAdminHelp.Core.Attributes;

namespace TheIsleAdminHelp.Core.Enums
{
    public enum DinosaurRace
    {
        //Carnivores
        [Diet(Diet.Carnivore)] Allosaurus,
        [Diet(Diet.Carnivore)] Carnotaurus,
        [Diet(Diet.Carnivore)] Ceratosaurus,
        [Diet(Diet.Carnivore)] Deinosuchus,
        [Diet(Diet.Carnivore)] Dilophosaurus,
        [Diet(Diet.Carnivore)] Herrerasaurus,
        [Diet(Diet.Carnivore)] Omniraptor,
        [Diet(Diet.Carnivore)] Pteranodon,
        [Diet(Diet.Carnivore)] Troodon,
        [Diet(Diet.Carnivore)] Tyrannosaurus,
        //Herbivores
        [Diet(Diet.Herbivore)] Diabloceratops,
        [Diet(Diet.Herbivore)] Dryosaurus,
        [Diet(Diet.Herbivore)] Hypsilophodon,
        [Diet(Diet.Herbivore)] Maiasaura,
        [Diet(Diet.Herbivore)] Pachycephalosaurus,
        [Diet(Diet.Herbivore)] Stegosaurus,
        [Diet(Diet.Herbivore)] Tenontosaurus,
        [Diet(Diet.Herbivore)] Triceratops,
        //Omnivores
        [Diet(Diet.Omnivore)] Beipiaosaurus,
        [Diet(Diet.Omnivore)] Gallimimus,

        Autre
    }
}
