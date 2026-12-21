// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SasRasp20240727.Models
{
    public class DescribeSasEcsAttachMsgResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of RASP onboarding details for the ECS asset.</para>
        /// </summary>
        [NameInMap("EcsAttachMsgList")]
        [Validation(Required=false)]
        public List<DescribeSasEcsAttachMsgResponseBodyEcsAttachMsgList> EcsAttachMsgList { get; set; }
        public class DescribeSasEcsAttachMsgResponseBodyEcsAttachMsgList : TeaModel {
            /// <summary>
            /// <para>The RASP accessed state. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0: Success.</description></item>
            /// <item><description>-1: Dynamic injection exception.</description></item>
            /// <item><description>-2: No RASP instance exists for the corresponding PID.</description></item>
            /// <item><description>-11: Dynamic installation timeout.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AttachState")]
            [Validation(Required=false)]
            public int? AttachState { get; set; }

            /// <summary>
            /// <para>The RASP onboarding time. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1711555200</para>
            /// </summary>
            [NameInMap("AttachTime")]
            [Validation(Required=false)]
            public long? AttachTime { get; set; }

            /// <summary>
            /// <para>The command line used to start the process.</para>
            /// 
            /// <b>Example:</b>
            /// <para>java -jar app.jar</para>
            /// </summary>
            [NameInMap("CmdLine")]
            [Validation(Required=false)]
            public string CmdLine { get; set; }

            /// <summary>
            /// <para>The exception information during the RASP onboarding process.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Manually onboarded</para>
            /// </summary>
            [NameInMap("ErrorMsg")]
            [Validation(Required=false)]
            public string ErrorMsg { get; set; }

            /// <summary>
            /// <para>The process ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345</para>
            /// </summary>
            [NameInMap("Pid")]
            [Validation(Required=false)]
            public int? Pid { get; set; }

            /// <summary>
            /// <para>The raw onboarding information reported by the probe in text format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>attach success</para>
            /// </summary>
            [NameInMap("RawMessage")]
            [Validation(Required=false)]
            public string RawMessage { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DF0B5683-6BD3-5FDC-AC67-774F8414DF0A</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of onboarding detail records that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>289</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
