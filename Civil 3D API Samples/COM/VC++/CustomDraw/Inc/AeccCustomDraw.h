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

class AeccCustomDrawImp;
enum AeccDisplayOrientation;
interface IAcadBlock;
interface IAeccAlignment;
interface IAeccProfile;
interface IAeccProfileView;
interface IAeccSection;
interface IAeccSectionView;
interface IAeccSampleLine;
interface IAeccSurface;
interface IAeccPoints;
interface IAeccParcelSegment;
interface IAeccParcel;
interface IAeccPointGroup;
interface IAeccSubassembly;
interface IAeccAssembly;
interface IAeccCorridor;
interface IAeccPipe;
interface IAeccStructure;
interface IAeccPoint;


/////////////////////////////////////////////////////////////////////////////
// AeccCustomDraw
/////////////////////////////////////////////////////////////////////////////

/* Summary
   Applies custom drawing to several types of Autodesk Civil 3D
   custom objects.
   Remarks
   To apply custom drawing to several types of Autodesk Civil 3D
   custom objects
     1. Build an ARX application that links with the
        AeccCustomDrawNN.lib library (where NN is the Autodesk Civil
        3D module version number.)
     2. Include this header file as necessary.
     3. In the application's acrxEntryPoint function, declare a
        static instance of an AeccCustomDraw object.
     4. When the AcRx::kInitAppMsg message is received, register
        one or more draw callbacks using the appropriate method(s) on
        the AeccCustomDraw object.
     5. When the AcRx::kUnloadAppMsg message is received, be
        sure to unregister your application's callbacks using the
        clearAll() method on the AeccCustomDraw object.
     6. When one of your application's callbacks is called
        during the draw of an Autodesk Civil 3D object, you can add
        data to be drawn with the object by using the various Add
        methods on the IAcadObject interface for the anonymous block
        that is passed to the callback.
     7. Your callback will also receive an interface pointer for
        the object that is currently being drawn. Use the read-only
        methods on the received IAeccXXX interface to read data about
        the object to help in your draw. <emit &nbsp;><b>Warning<emit &nbsp;></b>
        Do not attempt to write to the IAeccXXX interface.
     8. Finally, have your callback return true if you want
        Autodesk Civil 3D to draw the contents of the anonymous block
        and false if you don't.                                                   */
class AeccCustomDraw 
{
public:

    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="pszAppName">Constant reference to your application's unique application name.</param>
    AeccCustomDraw
    (
        LPCTSTR pszAppName                  //  => unique application name
    );

    // Custom draw class destructor.

    /// <summary>
    /// Destructor.
    /// </summary>
    ~AeccCustomDraw();                          // this also calls clearAll()


    /// <summary>
    /// Clears all custom-draw callback methods defined by your application.
    /// </summary>
    void clearAll();


    /// <summary>
    /// Defines the signature for the callback method used to draw custom alignments.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation.</param>
    /// <param name="pAlignment"> The IAeccAlignment COM interface to the alignment being drawn.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the alignment.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccAlignmentDraw )         // <= return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccAlignment *pAlignment,             //  => alignment to draw
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );


    /// <summary>
    /// Sets the callback method used to draw custom alignments.
    /// </summary>
    void setAlignmentDraw( AeccAlignmentDraw pCallback );


    /// <summary>
    /// Defines the signature for the callback method used to draw a custom profile.
    /// </summary>
    /// <param name="viewMode"> Defines the current view orientation.</param>
    /// <param name="pProfile"> The IAeccProfile COM interface to the profile being drawn.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the profile.
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccProfileDraw )           // <= return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccProfile *pProfile,                 //  => profile to draw
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );


    /// <summary>
    /// Sets the callback method used to draw custom profiles.
    /// </summary>
    void setProfileDraw( AeccProfileDraw pCallback );


    /// <summary>
    /// Defines the signature for the callback method used to draw a custom profile view.
    /// </summary>
    /// <param name="viewMode"> Defines the current view orientation.</param>
    /// <param name="pProfileView"> The IAeccProfileView COM interface to the profile view being drawn.</param>
    /// <param name="varOrigin"> Specifies the 3D-coordinate origin of profile view.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the profile view.
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccProfileViewDraw )       // <= return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccProfileView *pProfileView,         //  => profile view to draw
        const VARIANT &varOrigin,               //  => profile view's origin
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );


    /// <summary>
    /// Sets the callback method used to draw custom profile views.
    /// </summary>
    void setProfileViewDraw( AeccProfileViewDraw pCallback );


    /// <summary>
    /// Defines the signature for the callback method used to draw a custom profile view band.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation</param>
    /// <param name="pProfileView"> The IAeccProfileView COM interface to the profile view for the band being draw.</param>
    /// <param name="varOrigin"> Specifies the 3D-coordinate origin of profile view band.</param>
    /// <param name="nBandIndex"> Specifies the zero-based index of the band currently being drawn.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the profile view band.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccProfileViewBandDraw )   // <=  return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccProfileView *pProfileView,         //  => profile view containing band
        const VARIANT &varOrigin,               //  => profile view band's origin
        const int nBandIndex,                   //  => profile view band's index
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );


    /// <summary>
    /// Sets the callback method used to draw custom profile view bands.
    /// </summary>
    void setProfileViewBandDraw( AeccProfileViewBandDraw pCallback );


    /// <summary>
    /// Defines the signature for the callback method used to draw a custom section.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation.</param>
    /// <param name="pSection"> The IAeccSection COM interface to the section being drawn.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the section.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccSectionDraw )           // <=  return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccSection *pSection,                 //  => section to draw
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );

    /// <summary>
    /// Sets the callback method used to draw custom sections.
    /// </summary>
    void setSectionDraw( AeccSectionDraw pCallback );


    /// <summary>
    /// Defines the signature for the callback method used to draw a custom section view.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation.</param>
    /// <param name="pSectionView"> The IAeccSectionView COM interface to the section view being drawn.</param>
    /// <param name="varOrigin"> Specifies the 3D-coordinate origin of section view.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the section view.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccSectionViewDraw )       // <=  return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccSectionView *pSectionView,         //  => section view to draw
        const VARIANT &varOrigin,               //  => section view's origin
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );


    /// <summary>
    /// Sets the callback method used to draw custom section views.
    /// </summary>
    void setSectionViewDraw( AeccSectionViewDraw pCallback );


    /// <summary>
    /// Defines the signature for the callback method used to draw a custom section view band.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation.</param>
    /// <param name="pSectionView"> The IAeccSectionView COM interface to the section view for the band being drawn.</param>
    /// <param name="varOrigin"> Specifies the 3D-coordinate origin of section view band.</param>
    /// <param name="nBandIndex"> Specifies the zero-based index of the band currently being drawn.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the section view band.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccSectionViewBandDraw )   // <=  return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccSectionView *pSectionView,         //  => section view containing band
        const VARIANT &varOrigin,               //  => section view band's origin
        const int nBandIndex,                   //  => profile view band's index
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );


    /// <summary>
    /// Sets the callback method used to draw custom section view bands.
    /// </summary>
    void setSectionViewBandDraw( AeccSectionViewBandDraw pCallback );


    /// <summary>
    /// Defines the signature for the callback method used to draw a custom sample line.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation</param>
    /// <param name="pSampleLine"> The IAeccSampleLine COM interface to the sample line being drawn.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the sample line.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccSampleLineDraw )        // <= return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccSampleLine *pSampleLine,           //  => sample line to draw
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );


    /// <summary>
    /// Sets the callback method used to draw custom sample lines.
    /// </summary>
    void setSampleLineDraw( AeccSampleLineDraw pCallback );


    /// <summary>
    /// Defines the signature for the callback method used to draw a custom surface.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation.</param>
    /// <param name="pSurface"> The IAeccSurface COM interface to the surface being drawn.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the surface.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccSurfaceDraw )           // <=  return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccSurface *pSurface,                 //  => surface to draw
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );

    /// <summary>
    /// Sets the callback method used to draw custom surfaces.
    /// </summary>
    void setSurfaceDraw( AeccSurfaceDraw pCallback );


    /// <summary>
    /// Defines the signature for the callback method used to draw a custom point group.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation.</param>
    /// <param name="pPoints"> The IAeccPoints COM interface to the collection of all points.</param>
    /// <param name="pPointGroup"> The IAeccPointGroup COM interface to the point group being drawn.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the point group.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccPointGroupDraw )        // <=  return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccPoints *pPoints,                   //  => points collection
        IAeccPointGroup *pPointGroup,           //  => point group to draw
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );


    /// <summary>
    /// Sets the callback method used to draw custom point groups.
    /// </summary>
    void setPointGroupDraw( AeccPointGroupDraw pCallback );


    /// <summary>
    /// Defines the signature for the callback method used to draw a custom point.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation.</param>
    /// <param name="pPoint"> The IAeccPoint COM interface to the point being drawn.</param>
    /// <param name="pPointGroup"> The IAeccPointGroup COM interface to the point's primary point group.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the point group.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccCogoPointDraw )        // <=  return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccPoint *pPoint,                        //  => point to draw
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );


    /// <summary>
    /// Sets the callback method used to draw custom point groups.
    /// </summary>
    void setCogoPointDraw( AeccCogoPointDraw pCallback );


    /// <summary>
    /// Defines the signature for the callback method used to draw a custom parcel segment.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation.</param>
    /// <param name="pParcelSegment"> The IAeccParcelSegment COM interface to the parcel segment being drawn.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the parcel segment.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccParcelSegmentDraw )     // <=  return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccParcelSegment *pParcelSegment,     //  => parcel segment to draw
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );


    /// <summary>
    /// Sets the callback method used to draw custom parcel segments.
    /// </summary>
    void setParcelSegmentDraw( AeccParcelSegmentDraw pCallback );


    /// <summary>
    /// Defines the signature for the callback method used to draw a custom parcel.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation.</param>
    /// <param name="pParcel"> The IAeccParcel COM interface to the parcel being drawn.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the parcel.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccParcelDraw )            // <=  return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccParcel *pParcel,                   //  => parcel to draw
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );


    /// <summary>
    /// Sets the callback method used to draw custom parcels.
    /// </summary>
    void setParcelDraw( AeccParcelDraw pCallback );


    /// <summary>
    /// Defines the signature for the callback method used to draw a custom subassembly.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation.</param>
    /// <param name="pSubassembly">  The IAeccSubassembly COM interface to the subassembly being drawn.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the subassembly.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccSubassemblyDraw )       // <=  return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccSubassembly *pSubassembly,         //  => subassembly to draw
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );
    /// <summary>
    /// Sets the callback method used to draw custom subassemblies.
    /// </summary>
    void setSubassemblyDraw( AeccSubassemblyDraw );


    /// <summary>
    /// Defines the signature for the callback method used to draw a custom assembly.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation.</param>
    /// <param name="pAssembly">  The IAeccAssembly COM interface to the assembly being drawn.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the assembly.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccAssemblyDraw )          // <=  return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccAssembly *pAssembly,               //  => assembly to draw
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );
    /// <summary>
    /// Sets the callback method used to draw custom assemblies.
    /// </summary>
    void setAssemblyDraw( AeccAssemblyDraw );

    /// <summary>
    /// Defines the signature for the callback method used to draw a custom corridor.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation.</param>
    /// <param name="pCorridor">  The IAeccCorridor COM interface to the corridor being drawn.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the corridor.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccCorridorDraw )          // <=  return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccCorridor *pCorridor,               //  => corridor to draw
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );
    /// <summary>
    /// Sets the callback method used to draw custom corridors.
    /// </summary>
    void setCorridorDraw( AeccCorridorDraw );



    /// <summary>
    /// Defines the signature for the callback method used to draw a custom pipe.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation.</param>
    /// <param name="pPipe">  The IAeccPipe COM interface to the pipe being drawn.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the pipe.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccPipeDraw )              // <=  return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccPipe *pPipe,                       //  => pipe to draw
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );
    /// <summary>
    /// Sets the callback method used to draw custom pipes.
    /// </summary>
    void setPipeDraw( AeccPipeDraw );

    /// <summary>
    /// Defines the signature for the callback method used to draw a custom structure.
    /// </summary>
    /// <param name="viewMode"> Specifies the current view orientation.</param>
    /// <param name="pStructure">  The IAeccStructure COM interface to the structure being drawn.</param>
    /// <param name="pAnonymousBlock"> Anonymous block containing custom graphics that you want drawn 
    /// with the structure.</param>
    /// <returns>
    /// Returns true if you want Autodesk Civil 3D to draw the block.
    /// </returns>
    typedef bool ( *AeccStructureDraw )         // <=  return true to draw block
    (
        const AeccDisplayOrientation &viewMode, //  => view orientation
        IAeccStructure *pStructure,             //  => corridor to draw
        IAcadBlock *pAnonymousBlock             // <=> anonymous block to draw
    );
    /// <summary>
    /// Sets the callback method used to draw custom structures.
    /// </summary>
    void setStructureDraw( AeccStructureDraw );















private:

    AeccCustomDrawImp *m_pImp;                  // pointer to implementation class


    // outlawed methods
    AeccCustomDraw();                           // should never instantiate like this
    AeccCustomDraw(const AeccCustomDraw&);      // copy constructor not allowed
    AeccCustomDraw& operator=(AeccCustomDraw&); // assignment operator not allowed
};



