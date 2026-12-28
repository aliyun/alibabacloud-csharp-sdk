// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateAlertRuleTemplateArmsSyncResponseBody : TeaModel {
        /// <summary>
        /// <para>The synchronization statistics for ARMS alert rule templates.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public UpdateAlertRuleTemplateArmsSyncResponseBodyData Data { get; set; }
        public class UpdateAlertRuleTemplateArmsSyncResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of ARMS alert rule templates that failed to be converted to CloudMonitor 2.0 templates.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("convertFailed")]
            [Validation(Required=false)]
            public int? ConvertFailed { get; set; }

            /// <summary>
            /// <para>The number of ARMS alert rule templates for which exceptions occurred when querying, creating, or updating CloudMonitor 2.0 templates.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("failed")]
            [Validation(Required=false)]
            public int? Failed { get; set; }

            /// <summary>
            /// <para>The number of ARMS alert rule templates skipped during the synchronization.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("skipped")]
            [Validation(Required=false)]
            public int? Skipped { get; set; }

            /// <summary>
            /// <para>The number of CloudMonitor 2.0 alert rule templates created during the synchronization.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6</para>
            /// </summary>
            [NameInMap("success")]
            [Validation(Required=false)]
            public int? Success { get; set; }

            /// <summary>
            /// <para>The total number of ARMS alert rule templates under the current user queried at the beginning of the synchronization.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("total")]
            [Validation(Required=false)]
            public int? Total { get; set; }

            /// <summary>
            /// <para>The number of existing CloudMonitor 2.0 alert rule templates updated during the synchronization.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("updated")]
            [Validation(Required=false)]
            public int? Updated { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>d29a5326-8f4c-4b6c-9131-15c8f5a9bc50</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
