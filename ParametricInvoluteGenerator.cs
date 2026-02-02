using System;
using System.Collections.Generic;
using TopSolid.Kernel.Automating;
using TopSolid.Cad.Design.Automating;

namespace InvoluteOfCircle
{
    /// <summary>
    /// Enhanced involute generator following TopSolid best practices
    /// Based on professional gear design workflow
    /// </summary>
    public class ParametricInvoluteGenerator
    {
        private DocumentId documentId;
        private double involutePrecision = 100;

        /// <summary>
        /// Creates a parametric gear profile with editable parameters
        /// Following TopSolid professional workflow
        /// </summary>
        /// <param name="docId">The document identifier.</param>
        /// <param name="module">The gear module.</param>
        /// <param name="numberOfTeeth">The number of teeth.</param>
        /// <param name="pressureAngle">The pressure angle in degrees.</param>
        /// <param name="profileShift">Profile shift coefficient (default 0).</param>
        /// <returns>The created sketch element ID</returns>
        public ElementId CreateParametricGearProfile(
            DocumentId docId, 
            double module, 
            int numberOfTeeth, 
            double pressureAngle = 20.0,
            double profileShift = 0.0)
        {
            documentId = docId;

            //Create parameters in the document first (following video approach)
            List<ElementId> gearParameters = CreateGearParameters(module, numberOfTeeth, pressureAngle, profileShift);

            //Calculate gear parameters (using standard formulas)
            double pitchDiameter = module * numberOfTeeth;
            double pitchRadius = pitchDiameter / 2.0;
            double addendum = module * (1.0 + profileShift);
            double dedendum = module * (1.25 - profileShift);
            double baseRadius = pitchRadius * Math.Cos(DegreeToRadian(pressureAngle));
            double outerRadius = pitchRadius + addendum;
            double rootRadius = pitchRadius - dedendum;

            //Create a sketch in XY plane at origin
            ElementId sketchId = TopSolidHost.Sketches2D.CreateSketchIn3D(documentId,
                new SmartPlane3D(TopSolidHost.Geometries3D.GetAbsoluteXYPlane(documentId), false),
                new SmartPoint3D(TopSolidHost.Geometries3D.GetAbsoluteOriginPoint(documentId)),
                false,
                new SmartDirection3D(TopSolidHost.Geometries3D.GetAbsoluteYAxis(documentId), false));

            try
            {
                //Start modifications of the sketch
                TopSolidHost.Sketches2D.StartModification(sketchId);

                //Create center point
                Point2D center = new Point2D(0.0, 0.0);
                ElementItemId centerVertex = TopSolidHost.Sketches2D.CreateVertex(center);

                //Create reference circles (construction) - like in the video
                CreateReferenceCircles(centerVertex, baseRadius, pitchRadius, outerRadius, rootRadius);

                //Calculate involute parameters
                double involuteAnglePitch = Math.Sqrt(Math.Pow(pitchRadius / baseRadius, 2) - 1);
                double involuteAngleOuter = Math.Sqrt(Math.Pow(outerRadius / baseRadius, 2) - 1);

                //Calculate tooth thickness at pitch circle
                double toothThicknessAngle = (Math.PI / (2.0 * numberOfTeeth)) + 
                                            (2.0 * profileShift * Math.Tan(DegreeToRadian(pressureAngle)) / numberOfTeeth) +
                                            involuteAnglePitch - 
                                            DegreeToRadian(pressureAngle);

                //Create involute curves for one tooth
                CreateInvoluteToothProfile(
                    baseRadius, 
                    outerRadius, 
                    rootRadius,
                    involuteAngleOuter, 
                    toothThicknessAngle,
                    numberOfTeeth);

                //Finish modifications of the sketch
                TopSolidHost.Sketches2D.EndModification();

                return sketchId;
            }
            catch (Exception)
            {
                //If error, end modification without saving
                TopSolidHost.Sketches2D.EndModification();
                throw;
            }
        }

        /// <summary>
        /// Creates gear parameters in the document (like in the video)
        /// </summary>
        private List<ElementId> CreateGearParameters(double module, int numberOfTeeth, double pressureAngle, double profileShift)
        {
            List<ElementId> parameters = new List<ElementId>();

            try
            {
                //Get existing parameters
                List<ElementId> docParams = TopSolidHost.Parameters.GetParameters(documentId);

                //Create module parameter
                ElementId moduleParam = CreateOrUpdateParameter(docParams, "GearModule", module, UnitType.Length, "mm");
                if (!moduleParam.IsEmpty) parameters.Add(moduleParam);

                //Create number of teeth parameter
                ElementId teethParam = CreateOrUpdateParameter(docParams, "NumberOfTeeth", numberOfTeeth);
                if (!teethParam.IsEmpty) parameters.Add(teethParam);

                //Create pressure angle parameter
                ElementId angleParam = CreateOrUpdateParameter(docParams, "PressureAngle", pressureAngle, UnitType.Angle, "°");
                if (!angleParam.IsEmpty) parameters.Add(angleParam);

                //Create profile shift parameter
                ElementId shiftParam = CreateOrUpdateParameter(docParams, "ProfileShift", profileShift);
                if (!shiftParam.IsEmpty) parameters.Add(shiftParam);
            }
            catch (Exception ex)
            {
                //If parameter creation fails, continue without parameters
                System.Diagnostics.Debug.WriteLine($"Parameter creation warning: {ex.Message}");
            }

            return parameters;
        }

        /// <summary>
        /// Creates or updates a real parameter
        /// </summary>
        private ElementId CreateOrUpdateParameter(List<ElementId> existingParams, string name, double value, UnitType unitType = UnitType.None, string unitSymbol = "")
        {
            try
            {
                //Search for existing parameter
                ElementId existingParam = existingParams.Find(p => TopSolidHost.Elements.GetName(p) == name);

                if (!existingParam.IsEmpty && TopSolidHost.Parameters.GetParameterType(existingParam) == ParameterType.Real)
                {
                    //Update existing parameter
                    if (unitType != UnitType.None)
                    {
                        int conversionIndex = TopSolidHost.Units.SearchUnit(unitType, unitSymbol);
                        double siValue = TopSolidHost.Units.ConvertToSI(unitType, conversionIndex, value);
                        TopSolidHost.Parameters.SetRealValue(existingParam, siValue);
                    }
                    else
                    {
                        TopSolidHost.Parameters.SetRealValue(existingParam, value);
                    }
                    return existingParam;
                }
            }
            catch
            {
                //If update fails, parameter doesn't exist or wrong type
            }

            return ElementId.Empty;
        }

        /// <summary>
        /// Creates or updates an integer parameter
        /// </summary>
        private ElementId CreateOrUpdateParameter(List<ElementId> existingParams, string name, int value)
        {
            try
            {
                //Search for existing parameter
                ElementId existingParam = existingParams.Find(p => TopSolidHost.Elements.GetName(p) == name);

                if (!existingParam.IsEmpty && TopSolidHost.Parameters.GetParameterType(existingParam) == ParameterType.Integer)
                {
                    //Update existing parameter
                    TopSolidHost.Parameters.SetIntegerValue(existingParam, value);
                    return existingParam;
                }
            }
            catch
            {
                //If update fails, parameter doesn't exist or wrong type
            }

            return ElementId.Empty;
        }

        /// <summary>
        /// Creates reference circles (base, pitch, outer, root)
        /// </summary>
        private void CreateReferenceCircles(ElementItemId centerVertex, double baseRadius, double pitchRadius, double outerRadius, double rootRadius)
        {
            //Base circle (most important for involute)
            ElementItemId baseCircle = TopSolidHost.Sketches2D.CreateCircleSegment(centerVertex, baseRadius);
            TopSolidHost.Sketches2D.MakeSegmentConstruction(baseCircle);

            //Pitch circle (theoretical meshing circle)
            ElementItemId pitchCircle = TopSolidHost.Sketches2D.CreateCircleSegment(centerVertex, pitchRadius);
            TopSolidHost.Sketches2D.MakeSegmentConstruction(pitchCircle);

            //Outer circle (addendum circle)
            ElementItemId outerCircle = TopSolidHost.Sketches2D.CreateCircleSegment(centerVertex, outerRadius);
            TopSolidHost.Sketches2D.MakeSegmentConstruction(outerCircle);

            //Root circle (dedendum circle)
            ElementItemId rootCircle = TopSolidHost.Sketches2D.CreateCircleSegment(centerVertex, rootRadius);
            TopSolidHost.Sketches2D.MakeSegmentConstruction(rootCircle);
        }

        /// <summary>
        /// Creates the involute tooth profile (left and right sides)
        /// </summary>
        private void CreateInvoluteToothProfile(
            double baseRadius, 
            double outerRadius, 
            double rootRadius,
            double involuteAngleOuter, 
            double toothThicknessAngle,
            int numberOfTeeth)
        {
            //Create right involute (positive side)
            List<ElementItemId> rightInvolutePoints = CalculateInvolutePoints(
                baseRadius, 
                0.0, 
                RadianToDegree(involuteAngleOuter), 
                0.0, 
                0.0, 
                RadianToDegree(toothThicknessAngle / 2.0));

            if (rightInvolutePoints.Count > 1)
            {
                ElementItemId rightInvoluteSegment = TopSolidHost.Sketches2D.CreateBSplineSegment(rightInvolutePoints, false);
                TopSolidHost.Sketches2D.MakeSegmentNotConstruction(rightInvoluteSegment);
            }

            //Create left involute (negative side - mirrored)
            List<ElementItemId> leftInvolutePoints = CalculateInvolutePoints(
                baseRadius, 
                0.0, 
                RadianToDegree(involuteAngleOuter), 
                0.0, 
                0.0, 
                -RadianToDegree(toothThicknessAngle / 2.0));

            if (leftInvolutePoints.Count > 1)
            {
                ElementItemId leftInvoluteSegment = TopSolidHost.Sketches2D.CreateBSplineSegment(leftInvolutePoints, false);
                TopSolidHost.Sketches2D.MakeSegmentNotConstruction(leftInvoluteSegment);
            }

            //Add construction lines for tooth centerline and edges
            CreateToothConstructionLines(baseRadius, outerRadius, toothThicknessAngle, numberOfTeeth);
        }

        /// <summary>
        /// Creates construction lines for tooth reference
        /// </summary>
        private void CreateToothConstructionLines(double baseRadius, double outerRadius, double toothThicknessAngle, int numberOfTeeth)
        {
            //Tooth centerline (radial line at center)
            Point2D center = new Point2D(0.0, 0.0);
            Point2D centerlineEnd = new Point2D(0.0, outerRadius * 1.1);
            
            ElementItemId centerPoint = TopSolidHost.Sketches2D.CreateVertex(center);
            ElementItemId centerlineEndPoint = TopSolidHost.Sketches2D.CreateVertex(centerlineEnd);
            ElementItemId centerline = TopSolidHost.Sketches2D.CreateLineSegment(centerPoint, centerlineEndPoint);
            TopSolidHost.Sketches2D.MakeSegmentConstruction(centerline);

            //Tooth angle reference lines
            double toothAngle = 2.0 * Math.PI / numberOfTeeth;
            
            //Right boundary
            double rightAngle = toothAngle / 2.0;
            Point2D rightEnd = new Point2D(
                outerRadius * 1.1 * Math.Sin(rightAngle),
                outerRadius * 1.1 * Math.Cos(rightAngle));
            ElementItemId rightEndPoint = TopSolidHost.Sketches2D.CreateVertex(rightEnd);
            ElementItemId rightBoundary = TopSolidHost.Sketches2D.CreateLineSegment(centerPoint, rightEndPoint);
            TopSolidHost.Sketches2D.MakeSegmentConstruction(rightBoundary);

            //Left boundary
            double leftAngle = -toothAngle / 2.0;
            Point2D leftEnd = new Point2D(
                outerRadius * 1.1 * Math.Sin(leftAngle),
                outerRadius * 1.1 * Math.Cos(leftAngle));
            ElementItemId leftEndPoint = TopSolidHost.Sketches2D.CreateVertex(leftEnd);
            ElementItemId leftBoundary = TopSolidHost.Sketches2D.CreateLineSegment(centerPoint, leftEndPoint);
            TopSolidHost.Sketches2D.MakeSegmentConstruction(leftBoundary);
        }

        /// <summary>
        /// Calculates involute curve points
        /// </summary>
        private List<ElementItemId> CalculateInvolutePoints(
            double baseRadius, 
            double startAngleDeg, 
            double endAngleDeg, 
            double offsetX, 
            double offsetY, 
            double rotationAngleDeg = 0.0)
        {
            List<ElementItemId> pointList = new List<ElementItemId>();

            //Convert angles to radians
            double startAngle = DegreeToRadian(startAngleDeg);
            double endAngle = DegreeToRadian(endAngleDeg);
            double rotationAngle = DegreeToRadian(rotationAngleDeg);

            //Calculate step size
            double angleRange = endAngle - startAngle;
            double angleStep = angleRange / involutePrecision;

            //Generate points along the involute curve
            for (double t = 0; t <= involutePrecision; t++)
            {
                double theta = startAngle + (t * angleStep);

                //Involute parametric equations
                double x = baseRadius * (Math.Cos(theta) + theta * Math.Sin(theta));
                double y = baseRadius * (Math.Sin(theta) - theta * Math.Cos(theta));

                //Apply rotation if specified
                if (Math.Abs(rotationAngle) > 0.0001)
                {
                    double xRot = x * Math.Cos(rotationAngle) - y * Math.Sin(rotationAngle);
                    double yRot = x * Math.Sin(rotationAngle) + y * Math.Cos(rotationAngle);
                    x = xRot;
                    y = yRot;
                }

                //Apply offset
                Point2D point = new Point2D(x + offsetX, y + offsetY);

                //Create vertex and add to list
                ElementItemId vertex = TopSolidHost.Sketches2D.CreateVertex(point);
                pointList.Add(vertex);
            }

            return pointList;
        }

        /// <summary>
        /// Converts degrees to radians
        /// </summary>
        private double DegreeToRadian(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }

        /// <summary>
        /// Converts radians to degrees
        /// </summary>
        private double RadianToDegree(double radians)
        {
            return radians * 180.0 / Math.PI;
        }
    }
}
