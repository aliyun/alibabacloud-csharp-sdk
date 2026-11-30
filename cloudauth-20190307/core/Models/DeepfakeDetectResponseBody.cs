// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class DeepfakeDetectResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. A value of 200 indicates success, and other values indicate failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8FC3D6AC-9FED-4311-8DA7-C4BF47D9F260</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The returned result.</para>
        /// </summary>
        [NameInMap("ResultObject")]
        [Validation(Required=false)]
        public DeepfakeDetectResponseBodyResultObject ResultObject { get; set; }
        public class DeepfakeDetectResponseBodyResultObject : TeaModel {
            /// <summary>
            /// <para>The facial attribute output fields.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;age&quot;:49,&quot;env&quot;:&quot;other&quot;,&quot;expression&quot;:0,&quot;gender&quot;:1,&quot;glasses&quot;:1,&quot;hat&quot;:0,&quot;mask&quot;:0,&quot;others&quot;:0,&quot;smoking&quot;:0,&quot;tattoo&quot;:0}</para>
            /// </summary>
            [NameInMap("FaceAttributeInfo")]
            [Validation(Required=false)]
            public string FaceAttributeInfo { get; set; }

            /// <summary>
            /// <para>The risk result. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: low risk.</description></item>
            /// <item><description><b>1</b>: high risk.</description></item>
            /// <item><description><b>2</b>: suspicious.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Result")]
            [Validation(Required=false)]
            public string Result { get; set; }

            /// <summary>
            /// <para>The map of risk scores.</para>
            /// </summary>
            [NameInMap("RiskScore")]
            [Validation(Required=false)]
            public Dictionary<string, string> RiskScore { get; set; }

            /// <summary>
            /// <para>The risk tags. Multiple tags are separated by commas (,). Valid values:</para>
            /// <list type="bullet">
            /// <item><description>SuspectDeepForgery: suspected deepfake.</description></item>
            /// <item><description>SuspectPSFace: suspected synthetic attack.</description></item>
            /// <item><description>SuspectTemple: suspected black market attack.</description></item>
            /// <item><description>SuspectRemake: suspected recaptured face.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SuspectDeepForgery, SuspectPSFace</para>
            /// </summary>
            [NameInMap("RiskTag")]
            [Validation(Required=false)]
            public string RiskTag { get; set; }

        }

    }

}
