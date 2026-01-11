import sys
import os
import argparse
from core.processor import ImageProcessor, ColorMode
from core.config import AppConfig

class BatchProcessor:
    @staticmethod
    def run():
        parser = argparse.ArgumentParser(description="AutoAlphaChannel CLI Mode")
        parser.add_argument("-input", "-i", required=True, help="Input file or folder path")
        parser.add_argument("-output", "-o", help="Output folder (optional)")
        parser.add_argument("-mode", type=int, default=0, help="0:Auto, 1:Single, 2:Tolerance")
        parser.add_argument("-color", default="#FFFFFF", help="Target color (hex)")
        parser.add_argument("-tolerance", type=int, default=30, help="Color tolerance")
        parser.add_argument("-erosion", type=int, default=1, help="Edge erosion pixels")
        parser.add_argument("-overwrite", action="store_true", help="Overwrite original files")
        
        args = parser.parse_args()
        
        input_path = os.path.normpath(args.input)
        files = []
        
        if os.path.isfile(input_path):
            files.append(input_path)
        elif os.path.isdir(input_path):
            exts = {'.png', '.jpg', '.jpeg', '.bmp', '.webp', '.gif'}
            for f in os.listdir(input_path):
                if os.path.splitext(f)[1].lower() in exts:
                    files.append(os.path.join(input_path, f))
        else:
            print(f"Error: Path not found - {input_path}")
            sys.exit(1)
            
        print(f"Found {len(files)} files. Starting...")
        
        success = 0
        fail = 0
        
        for file_path in files:
            try:
                print(f"Processing {os.path.basename(file_path)}... ", end="", flush=True)
                
                img = ImageProcessor.process_image(
                    file_path, 
                    args.mode, 
                    args.color, 
                    args.tolerance, 
                    args.erosion
                )
                
                if img:
                    output_path = BatchProcessor.get_output_path(file_path, args)
                    
                    # 폴더 생성
                    os.makedirs(os.path.dirname(output_path), exist_ok=True)
                    
                    if os.path.normpath(file_path).lower() == os.path.normpath(output_path).lower():
                        temp = output_path + ".tmp"
                        img.save(temp, "PNG")
                        img.close() # PIL Close
                        os.replace(temp, output_path)
                    else:
                        img.save(output_path, "PNG")
                        
                    print("OK")
                    success += 1
                else:
                    print("Failed (Process Error)")
                    fail += 1
            except Exception as e:
                print(f"Failed: {e}")
                fail += 1
                
        print(f"Done. Success: {success}, Failed: {fail}")

    @staticmethod
    def get_output_path(input_path, args):
        if args.overwrite:
            base, _ = os.path.splitext(input_path)
            return base + ".png"
        
        if args.output:
            dir_name = args.output
        else:
            dir_name = os.path.dirname(input_path)
            
        base = os.path.basename(input_path)
        name, _ = os.path.splitext(base)
        return os.path.join(dir_name, f"{name}A.png")
