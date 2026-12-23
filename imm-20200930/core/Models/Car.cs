// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class Car : TeaModel {
        /// <summary>
        /// <para>The bounding box of the vehicle.</para>
        /// </summary>
        [NameInMap("Boundary")]
        [Validation(Required=false)]
        public Boundary Boundary { get; set; }

        /// <summary>
        /// <para>The vehicle color. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>white: White.</para>
        /// </description></item>
        /// <item><description><para>grey: Grey.</para>
        /// </description></item>
        /// <item><description><para>yellow: Yellow.</para>
        /// </description></item>
        /// <item><description><para>red: Red.</para>
        /// </description></item>
        /// <item><description><para>green: Green.</para>
        /// </description></item>
        /// <item><description><para>blue: Blue.</para>
        /// </description></item>
        /// <item><description><para>black: Black.</para>
        /// </description></item>
        /// <item><description><para>purple: Purple.</para>
        /// </description></item>
        /// <item><description><para>brown: Brown.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>white</para>
        /// </summary>
        [NameInMap("CarColor")]
        [Validation(Required=false)]
        public string CarColor { get; set; }

        /// <summary>
        /// <para>The confidence level of the vehicle color. The value ranges from 0 (lowest confidence level) to 1 (highest confidence level).</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.604</para>
        /// </summary>
        [NameInMap("CarColorConfidence")]
        [Validation(Required=false)]
        public double? CarColorConfidence { get; set; }

        /// <summary>
        /// <para>The vehicle type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>car: Car.</para>
        /// </description></item>
        /// <item><description><para>bus: Bus.</para>
        /// </description></item>
        /// <item><description><para>truck: Truck.</para>
        /// </description></item>
        /// <item><description><para>van: Van.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>van</para>
        /// </summary>
        [NameInMap("CarType")]
        [Validation(Required=false)]
        public string CarType { get; set; }

        /// <summary>
        /// <para>The confidence level of the vehicle type. The value ranges from 0 (lowest confidence level) to 1 (highest confidence level).</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.516</para>
        /// </summary>
        [NameInMap("CarTypeConfidence")]
        [Validation(Required=false)]
        public double? CarTypeConfidence { get; set; }

        /// <summary>
        /// <para>The confidence level of the vehicle. The value ranges from 0 (lowest confidence level) to 1 (highest confidence level).</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.999</para>
        /// </summary>
        [NameInMap("Confidence")]
        [Validation(Required=false)]
        public double? Confidence { get; set; }

        /// <summary>
        /// <para>The list of license plates.</para>
        /// </summary>
        [NameInMap("LicensePlates")]
        [Validation(Required=false)]
        public List<LicensePlate> LicensePlates { get; set; }

    }

}
