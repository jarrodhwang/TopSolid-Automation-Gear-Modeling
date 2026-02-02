using System;
using System.Collections.Generic;
using TopSolid.Kernel.Automating;
using TopSolid.Cad.Design.Automating;

namespace InvoluteOfCircle
{
    /// <summary>
    /// Helper class for creating involute curves in TopSolid sketches
    /// </summary>
    public class InvoluteGenerator
    {
        private DocumentId documentId;
        private double involutePrecision = 100; //Higher the double is, higher the precision will be

        /// <summary>
        /// Creates an involute curve from a base circle.
        /// </summary>
        /// <param name="docId">The document identifier.</param>
        /// <param name="baseRadius">The base circle radius.</param>
        /// <param name="startAngle">The start angle in degrees.</param>
        /// <param name="endAngle">The end angle in degrees.</param>
        /// <param name="offsetX">The X offset from origin.</param>
        /// <param name="offsetY">The Y offset from origin.</param>
        /// <returns>The created sketch element ID</returns>
        public ElementId CreateInvoluteCurve(DocumentId docId, double baseRadius, double startAngle, double endAngle, double offsetX = 0.0, double offsetY = 0.0)
        {
            documentId = docId;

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

                //Create the base circle for reference
                Point2D baseCircleCenter = new Point2D(offsetX, offsetY);
                ElementItemId baseCenterVertex = TopSolidHost.Sketches2D.CreateVertex(baseCircleCenter);
                ElementItemId baseCircleSegment = TopSolidHost.Sketches2D.CreateCircleSegment(baseCenterVertex, baseRadius);
                
                //Make the base circle as construction
                TopSolidHost.Sketches2D.MakeSegmentConstruction(baseCircleSegment);

                //Calculate involute points
                List<ElementItemId> involutePoints = CalculateInvolutePoints(baseRadius, startAngle, endAngle, offsetX, offsetY);

                //Create BSpline segment from involute points
                ElementItemId involuteSegment = TopSolidHost.Sketches2D.CreateBSplineSegment(involutePoints, false);
                
                //Make the involute segment not construction
                TopSolidHost.Sketches2D.MakeSegmentNotConstruction(involuteSegment);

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
        /// Creates a complete gear wheel with all teeth around the circumference.
        /// </summary>
        /// <param name="docId">The document identifier.</param>
        /// <param name="module">The gear module.</param>
        /// <param name="numberOfTeeth">The number of teeth.</param>
        /// <param name="pressureAngle">The pressure angle in degrees.</param>
        /// <returns>The created sketch element ID</returns>
        public ElementId CreateCompleteGearWheel(DocumentId docId, double module, int numberOfTeeth, double pressureAngle = 20.0)
        {
            documentId = docId;

            //Calculate gear parameters
            double pitchDiameter = module * numberOfTeeth;
            double pitchRadius = pitchDiameter / 2.0;
            double addendum = module;
            double dedendum = 1.25 * module;
            double baseRadius = pitchRadius * Math.Cos(DegreeToRadian(pressureAngle));
            double outerRadius = pitchRadius + addendum;
            double rootRadius = pitchRadius - dedendum;

            //Calculate tooth angle
            double toothAngle = 360.0 / numberOfTeeth;
            double toothAngleRad = DegreeToRadian(toothAngle);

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

                //Create reference circles (construction)
                Point2D center = new Point2D(0.0, 0.0);
                ElementItemId centerVertex = TopSolidHost.Sketches2D.CreateVertex(center);

                //Base circle
                ElementItemId baseCircle = TopSolidHost.Sketches2D.CreateCircleSegment(centerVertex, baseRadius);
                TopSolidHost.Sketches2D.MakeSegmentConstruction(baseCircle);

                //Pitch circle
                ElementItemId pitchCircle = TopSolidHost.Sketches2D.CreateCircleSegment(centerVertex, pitchRadius);
                TopSolidHost.Sketches2D.MakeSegmentConstruction(pitchCircle);

                //Outer circle
                ElementItemId outerCircle = TopSolidHost.Sketches2D.CreateCircleSegment(centerVertex, outerRadius);
                TopSolidHost.Sketches2D.MakeSegmentConstruction(outerCircle);

                //Root circle
                ElementItemId rootCircle = TopSolidHost.Sketches2D.CreateCircleSegment(centerVertex, rootRadius);
                TopSolidHost.Sketches2D.MakeSegmentConstruction(rootCircle);

                //Calculate involute parameters
                double involutAnglePitch = Math.Sqrt(Math.Pow(pitchRadius / baseRadius, 2) - 1);
                double involuteAngleOuter = Math.Sqrt(Math.Pow(outerRadius / baseRadius, 2) - 1);
                double toothThicknessAngle = (Math.PI / (2 * numberOfTeeth)) + involutAnglePitch - DegreeToRadian(pressureAngle);

                //Create all teeth around the gear
                for (int toothIndex = 0; toothIndex < numberOfTeeth; toothIndex++)
                {
                    //Calculate rotation angle for this tooth
                    double toothRotation = toothIndex * toothAngle;

                    //Create right involute (positive side)
                    List<ElementItemId> rightInvolutePoints = CalculateInvolutePoints(
                        baseRadius,
                        0.0,
                        RadianToDegree(involuteAngleOuter),
                        0.0,
                        0.0,
                        toothRotation + RadianToDegree(toothThicknessAngle / 2.0));

                    if (rightInvolutePoints.Count > 1)
                    {
                        ElementItemId rightInvoluteSegment = TopSolidHost.Sketches2D.CreateBSplineSegment(rightInvolutePoints, false);
                        TopSolidHost.Sketches2D.MakeSegmentNotConstruction(rightInvoluteSegment);
                    }

                    //Create left involute (negative side)
                    List<ElementItemId> leftInvolutePoints = CalculateInvolutePoints(
                        baseRadius,
                        0.0,
                        RadianToDegree(involuteAngleOuter),
                        0.0,
                        0.0,
                        toothRotation - RadianToDegree(toothThicknessAngle / 2.0));

                    if (leftInvolutePoints.Count > 1)
                    {
                        ElementItemId leftInvoluteSegment = TopSolidHost.Sketches2D.CreateBSplineSegment(leftInvolutePoints, false);
                        TopSolidHost.Sketches2D.MakeSegmentNotConstruction(leftInvoluteSegment);
                    }

                    //Create tooth tip arc (connecting the two involutes at outer radius)
                    double rightAngleAtOuter = toothRotation + RadianToDegree(toothThicknessAngle / 2.0) + RadianToDegree(involuteAngleOuter);
                    double leftAngleAtOuter = toothRotation - RadianToDegree(toothThicknessAngle / 2.0) + RadianToDegree(involuteAngleOuter);

                    Point2D rightOuterPoint = new Point2D(
                        outerRadius * Math.Sin(DegreeToRadian(rightAngleAtOuter)),
                        outerRadius * Math.Cos(DegreeToRadian(rightAngleAtOuter)));

                    Point2D leftOuterPoint = new Point2D(
                        outerRadius * Math.Sin(DegreeToRadian(leftAngleAtOuter)),
                        outerRadius * Math.Cos(DegreeToRadian(leftAngleAtOuter)));

                    ElementItemId rightOuterVertex = TopSolidHost.Sketches2D.CreateVertex(rightOuterPoint);
                    ElementItemId leftOuterVertex = TopSolidHost.Sketches2D.CreateVertex(leftOuterPoint);

                    //Create arc at tooth tip
                    ElementItemId toothTipArc = TopSolidHost.Sketches2D.CreateArcSegment(
                        rightOuterVertex,
                        leftOuterVertex,
                        center,
                        false);
                    TopSolidHost.Sketches2D.MakeSegmentNotConstruction(toothTipArc);

                    //Create radial lines at root (if root is below base circle)
                    if (rootRadius < baseRadius)
                    {
                        double rightAngleAtBase = toothRotation + RadianToDegree(toothThicknessAngle / 2.0);
                        double leftAngleAtBase = toothRotation - RadianToDegree(toothThicknessAngle / 2.0);

                        Point2D rightRootPoint = new Point2D(
                            rootRadius * Math.Sin(DegreeToRadian(rightAngleAtBase)),
                            rootRadius * Math.Cos(DegreeToRadian(rightAngleAtBase)));

                        Point2D rightBasePoint = new Point2D(
                            baseRadius * Math.Sin(DegreeToRadian(rightAngleAtBase)),
                            baseRadius * Math.Cos(DegreeToRadian(rightAngleAtBase)));

                        ElementItemId rightRootVertex = TopSolidHost.Sketches2D.CreateVertex(rightRootPoint);
                        ElementItemId rightBaseVertex = TopSolidHost.Sketches2D.CreateVertex(rightBasePoint);

                        ElementItemId rightRadialLine = TopSolidHost.Sketches2D.CreateLineSegment(rightRootVertex, rightBaseVertex);
                        TopSolidHost.Sketches2D.MakeSegmentNotConstruction(rightRadialLine);

                        Point2D leftRootPoint = new Point2D(
                            rootRadius * Math.Sin(DegreeToRadian(leftAngleAtBase)),
                            rootRadius * Math.Cos(DegreeToRadian(leftAngleAtBase)));

                        Point2D leftBasePoint = new Point2D(
                            baseRadius * Math.Sin(DegreeToRadian(leftAngleAtBase)),
                            baseRadius * Math.Cos(DegreeToRadian(leftAngleAtBase)));

                        ElementItemId leftRootVertex = TopSolidHost.Sketches2D.CreateVertex(leftRootPoint);
                        ElementItemId leftBaseVertex = TopSolidHost.Sketches2D.CreateVertex(leftBasePoint);

                        ElementItemId leftRadialLine = TopSolidHost.Sketches2D.CreateLineSegment(leftRootVertex, leftBaseVertex);
                        TopSolidHost.Sketches2D.MakeSegmentNotConstruction(leftRadialLine);

                        //Create root arc between teeth
                        double nextToothLeftAngle = (toothIndex + 1) * toothAngle - RadianToDegree(toothThicknessAngle / 2.0);
                        Point2D nextLeftRootPoint = new Point2D(
                            rootRadius * Math.Sin(DegreeToRadian(nextToothLeftAngle)),
                            rootRadius * Math.Cos(DegreeToRadian(nextToothLeftAngle)));

                        ElementItemId nextLeftRootVertex = TopSolidHost.Sketches2D.CreateVertex(nextLeftRootPoint);

                        ElementItemId rootArc = TopSolidHost.Sketches2D.CreateArcSegment(
                            rightRootVertex,
                            nextLeftRootVertex,
                            center,
                            false);
                        TopSolidHost.Sketches2D.MakeSegmentNotConstruction(rootArc);
                    }
                }

                //Finish modifications of the sketch
                TopSolidHost.Sketches2D.EndModification();

                //Set the sketch name for easy identification
                try
                {
                    TopSolidHost.Elements.SetName(sketchId, $"InvoluteGear_M{module * 1000:F1}_Z{numberOfTeeth}");
                }
                catch { }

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
        /// Creates a complete gear tooth profile with involute curves.
        /// </summary>
        /// <param name="docId">The document identifier.</param>
        /// <param name="module">The gear module.</param>
        /// <param name="numberOfTeeth">The number of teeth.</param>
        /// <param name="pressureAngle">The pressure angle in degrees.</param>
        /// <returns>The created sketch element ID</returns>
        public ElementId CreateGearToothProfile(DocumentId docId, double module, int numberOfTeeth, double pressureAngle = 20.0)
        {
            documentId = docId;

            //Calculate gear parameters
            double pitchDiameter = module * numberOfTeeth;
            double pitchRadius = pitchDiameter / 2.0;
            double addendum = module;
            double dedendum = 1.25 * module;
            double baseRadius = pitchRadius * Math.Cos(DegreeToRadian(pressureAngle));
            double outerRadius = pitchRadius + addendum;
            double rootRadius = pitchRadius - dedendum;

            //Calculate tooth angle
            double toothAngle = 360.0 / numberOfTeeth;
            double halfToothAngle = toothAngle / 2.0;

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

                //Create reference circles (construction)
                Point2D center = new Point2D(0.0, 0.0);
                ElementItemId centerVertex = TopSolidHost.Sketches2D.CreateVertex(center);

                //Base circle
                ElementItemId baseCircle = TopSolidHost.Sketches2D.CreateCircleSegment(centerVertex, baseRadius);
                TopSolidHost.Sketches2D.MakeSegmentConstruction(baseCircle);

                //Pitch circle
                ElementItemId pitchCircle = TopSolidHost.Sketches2D.CreateCircleSegment(centerVertex, pitchRadius);
                TopSolidHost.Sketches2D.MakeSegmentConstruction(pitchCircle);

                //Outer circle
                ElementItemId outerCircle = TopSolidHost.Sketches2D.CreateCircleSegment(centerVertex, outerRadius);
                TopSolidHost.Sketches2D.MakeSegmentConstruction(outerCircle);

                //Root circle
                ElementItemId rootCircle = TopSolidHost.Sketches2D.CreateCircleSegment(centerVertex, rootRadius);
                TopSolidHost.Sketches2D.MakeSegmentConstruction(rootCircle);

                //Calculate involute angle at pitch circle
                double involutAnglePitch = Math.Sqrt(Math.Pow(pitchRadius / baseRadius, 2) - 1);
                double involuteAngleOuter = Math.Sqrt(Math.Pow(outerRadius / baseRadius, 2) - 1);

                //Calculate tooth thickness angle at pitch circle
                double toothThicknessAngle = (Math.PI / (2 * numberOfTeeth)) + involutAnglePitch - DegreeToRadian(pressureAngle);

                //Create right involute (positive side)
                List<ElementItemId> rightInvolutePoints = CalculateInvolutePoints(
                    baseRadius, 
                    0.0, 
                    RadianToDegree(involuteAngleOuter), 
                    0.0, 
                    0.0, 
                    RadianToDegree(toothThicknessAngle / 2.0));

                ElementItemId rightInvoluteSegment = TopSolidHost.Sketches2D.CreateBSplineSegment(rightInvolutePoints, false);

                //Create left involute (negative side - mirrored)
                List<ElementItemId> leftInvolutePoints = CalculateInvolutePoints(
                    baseRadius, 
                    0.0, 
                    RadianToDegree(involuteAngleOuter), 
                    0.0, 
                    0.0, 
                    -RadianToDegree(toothThicknessAngle / 2.0));

                ElementItemId leftInvoluteSegment = TopSolidHost.Sketches2D.CreateBSplineSegment(leftInvolutePoints, false);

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
        /// Calculates involute curve points.
        /// </summary>
        /// <param name="baseRadius">The base circle radius.</param>
        /// <param name="startAngleDeg">The start angle in degrees.</param>
        /// <param name="endAngleDeg">The end angle in degrees.</param>
        /// <param name="offsetX">The X offset.</param>
        /// <param name="offsetY">The Y offset.</param>
        /// <param name="rotationAngleDeg">The rotation angle in degrees.</param>
        /// <returns>List of point vertices</returns>
        private List<ElementItemId> CalculateInvolutePoints(double baseRadius, double startAngleDeg, double endAngleDeg, double offsetX, double offsetY, double rotationAngleDeg = 0.0)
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
        /// Converts degrees to radians.
        /// </summary>
        /// <param name="degrees">The angle in degrees.</param>
        /// <returns>The angle in radians</returns>
        private double DegreeToRadian(double degrees)
        {
            return degrees * Math.PI / 180.0;
        }

        /// <summary>
        /// Converts radians to degrees.
        /// </summary>
        /// <param name="radians">The angle in radians.</param>
        /// <returns>The angle in degrees</returns>
        private double RadianToDegree(double radians)
        {
            return radians * 180.0 / Math.PI;
        }
    }
}
