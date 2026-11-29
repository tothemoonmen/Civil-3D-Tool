#pragma once
/////////////////////////////////////////////////////////////////////////////
//
//
// (C) Copyright 2003-2006 Autodesk, Inc. All rights reserved.
//
//                     ****  CONFIDENTIAL MATERIAL  ****
//
// The information contained herein is confidential, proprietary to
// Autodesk, Inc., and considered a trade secret.  Use of this information
// by anyone other than authorized employees of Autodesk, Inc. is granted
// only under a written nondisclosure agreement, expressly prescribing the
// the scope and manner of such use.
//
/////////////////////////////////////////////////////////////////////////////



/////////////////////////////////////////////////////////////////////////////
// Forward declarations

class AeccCustomEventImp;


/////////////////////////////////////////////////////////////////////////////
// AeccCustomEvent
/////////////////////////////////////////////////////////////////////////////

/* Summary
   Applies custom event to several types of Autodesk Civil 3D
   custom objects.
   Remarks
   To apply custom event to several types of Autodesk Civil 3D
   custom objects
     1. Build an ARX application that links with the
        AeccCustomEvent.lib library
     2. Include this header file as necessary.
     3. In the application's acrxEntryPoint function, declare a
        static instance of an AeccCustomEvent object.
     4. When the AcRx::kInitAppMsg message is received, register
        one or more event callbacks using the appropriate method(s) on
        the AeccCustomEvent object.
     5. When the AcRx::kUnloadAppMsg message is received, be
        sure to unregister your application's callbacks using the
        clearAll() method on the AeccCustomEvent object.
     6. Your callback(s) will then be call when the corresponding
        event occurs within Civil 3D.
     7. Your callback will receive an object id for the object being processed
        in the event.
*/

class AeccCustomEvent 
{
public:

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="pszAppName">Constant reference to your application's unique application name.</param>
    AeccCustomEvent
    (
        LPCTSTR pszAppName                  //  => unique application name
    );

    // Custom Event class destructor.

    /// <summary>
    /// Destructor.
    /// </summary>
    ~AeccCustomEvent();                          // this also calls clearAll()


    /// <summary>
    /// Clears all custom-event callback methods defined by your application.
    /// </summary>
    void clearAll();


    /// <summary>
    /// Defines the signature for the callback method used for the before corridor rebuild event.
    /// </summary>
    /// <param name="objectID"> The object ID of the corridor about to be rebuilt.</param>
    /// <returns>
    /// Always true.
    /// </returns>
    typedef bool ( *AeccBeforeCorridorRebuild )     // <= return true
    (
        const AcDbObjectId &objectID                // => corridor object id
    );


    /// <summary>
    /// Sets the callback method used for the before corridor rebuild event.
    /// </summary>
    void setBeforeCorridorRebuild( AeccBeforeCorridorRebuild pCallback );


    /// <summary>
    /// Defines the signature for the callback method used for the after corridor rebuild event.
    /// </summary>
    /// <param name="objectID"> The object ID of the corridor about to be rebuilt.</param>
    /// <returns>
    /// Always true.
    /// </returns>
    typedef bool ( *AeccAfterCorridorRebuild )      // <= return true
        (
        const AcDbObjectId &objectID                // => corridor object id
        );


    /// <summary>
    /// Sets the callback method used for the After corridor rebuild event.
    /// </summary>
    void setAfterCorridorRebuild( AeccAfterCorridorRebuild pCallback );



private:

    AeccCustomEventImp *m_pImp;                     // pointer to implementation class


    // outlawed methods
    AeccCustomEvent();                              // should never instantiate like this
    AeccCustomEvent(const AeccCustomEvent&);        // copy constructor not allowed
    AeccCustomEvent& operator=(AeccCustomEvent&);   // assignment operator not allowed
};



