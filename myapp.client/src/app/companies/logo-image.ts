const MAX_SIDE = 400;

// Chuni hui image ko chhota karke PNG data URL banata hai, taaki badi photo bhi halki ho jaye.
// File image na ho to error deta hai.
export async function toLogo(file: File): Promise<string> {
  const image = await createImageBitmap(file);
  const scale = Math.min(1, MAX_SIDE / Math.max(image.width, image.height));

  const canvas = document.createElement('canvas');
  canvas.width = Math.max(1, Math.round(image.width * scale));
  canvas.height = Math.max(1, Math.round(image.height * scale));

  const context = canvas.getContext('2d')!;
  context.imageSmoothingQuality = 'high';
  context.drawImage(image, 0, 0, canvas.width, canvas.height);
  image.close();

  return canvas.toDataURL('image/png');
}
