
async function hashFunction(pPassword) // hashes the input value with SHA256.
{
    const passArray = new TextEncoder().encode(pPassword);
    const hashTemp = await window.crypto.subtle.digest("SHA-256", passArray); // creates the hash digest.
    const hashArray = Array.from(new Uint8Array(hashTemp)); // converts the hash into an array of integers.
    const hashHex = await hashArray.map((v) => v.toString(16).padStart(2,"0")).join(""); // converts the int array to a hex string.
    return hashHex;
}

async function submitFunction() // calls the hash function before submitting
{
    let password = document.getElementById("pass").value;
    document.getElementById("hUser").value = document.getElementById("user").value; // passes the user field into the hidden form.
    let passHex = await hashFunction(password); // passes the password into hash function and waits for the result.
    document.getElementById("hPass").value = passHex; // passes the hashed password into the hidden form.
    document.getElementById("hForm").submit(); // submits the hidden form.
}

