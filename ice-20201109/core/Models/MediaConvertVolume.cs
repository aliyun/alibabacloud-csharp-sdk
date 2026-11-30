// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class MediaConvertVolume : TeaModel {
        /// <summary>
        /// <para>The target volume.</para>
        /// <list type="bullet">
        /// <item><description>This parameter takes effect only when Method is set to dynamic.</description></item>
        /// <item><description>Unit: dB.</description></item>
        /// <item><description>Value range: -70 to -5.</description></item>
        /// <item><description>Default value: -6.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>-6</para>
        /// </summary>
        [NameInMap("IntegratedLoudnessTarget")]
        [Validation(Required=false)]
        public int? IntegratedLoudnessTarget { get; set; }

        /// <summary>
        /// <para>The volume increase relative to the input audio.</para>
        /// <list type="bullet">
        /// <item><description>This parameter takes effect only when Method is set to linear.</description></item>
        /// <item><description>Unit: dB.</description></item>
        /// <item><description>Value range: up to 20 dB.</description></item>
        /// <item><description>Default value: -20 dB.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>-20</para>
        /// </summary>
        [NameInMap("Level")]
        [Validation(Required=false)]
        public int? Level { get; set; }

        /// <summary>
        /// <para>The fluctuation range relative to the target volume.</para>
        /// <list type="bullet">
        /// <item><description>This parameter takes effect only when Method is set to dynamic.</description></item>
        /// <item><description>Unit: dB.</description></item>
        /// <item><description>Value range: 1 to 20.</description></item>
        /// <item><description>Default value: 8.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>8</para>
        /// </summary>
        [NameInMap("LoudnessRangeTarget")]
        [Validation(Required=false)]
        public int? LoudnessRangeTarget { get; set; }

        /// <summary>
        /// <para>The volume adjustment method.</para>
        /// <list type="bullet">
        /// <item><description>auto: Automatic adjustment.</description></item>
        /// <item><description>dynamic: Dynamic adjustment.</description></item>
        /// <item><description>linear: Linear adjustment.</description></item>
        /// <item><description>Default value: dynamic.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>dynamic</para>
        /// </summary>
        [NameInMap("Method")]
        [Validation(Required=false)]
        public string Method { get; set; }

        /// <summary>
        /// <para>The peak volume.</para>
        /// <list type="bullet">
        /// <item><description>This parameter takes effect only when Method is set to dynamic.</description></item>
        /// <item><description>Unit: dB.</description></item>
        /// <item><description>Value range: -9 to 0.</description></item>
        /// <item><description>Default value: -1.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>-1</para>
        /// </summary>
        [NameInMap("TruePeak")]
        [Validation(Required=false)]
        public int? TruePeak { get; set; }

    }

}
