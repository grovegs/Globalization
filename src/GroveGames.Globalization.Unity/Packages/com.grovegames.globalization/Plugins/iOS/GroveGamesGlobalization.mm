#import <Foundation/Foundation.h>

extern "C"
{
    char *GroveGamesGlobalization_CopyRegionCode(void)
    {
        NSString *regionCode = [[NSLocale currentLocale] objectForKey:NSLocaleCountryCode];

        if (regionCode == nil)
        {
            return NULL;
        }

        const char *value = [regionCode UTF8String];
        char *copy = (char *)malloc(strlen(value) + 1);
        strcpy(copy, value);
        return copy;
    }
}
