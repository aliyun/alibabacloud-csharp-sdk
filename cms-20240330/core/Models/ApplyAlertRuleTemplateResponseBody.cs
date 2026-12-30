// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ApplyAlertRuleTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The application result of the alert rule template. When executed synchronously, this includes the rule processing statistics, processing details, and information about the successfully applied templates.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ApplyAlertRuleTemplateResponseBodyData Data { get; set; }
        public class ApplyAlertRuleTemplateResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of failures recorded during the template conversion phase.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("convertFailed")]
            [Validation(Required=false)]
            public string ConvertFailed { get; set; }

            /// <summary>
            /// <para>The list of template information corresponding to the alert rules that are successfully created or updated. This list is empty when no rules are successfully created or updated.</para>
            /// </summary>
            [NameInMap("data")]
            [Validation(Required=false)]
            public List<AlertRuleTemplate> Data { get; set; }

            /// <summary>
            /// <para>The number of alert rules that fail to be applied.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("failed")]
            [Validation(Required=false)]
            public string Failed { get; set; }

            /// <summary>
            /// <para>The list of processing details, such as the reasons for filter misses or alert rule delivery failures. This list is empty when there are no details.</para>
            /// </summary>
            [NameInMap("messages")]
            [Validation(Required=false)]
            public List<string> Messages { get; set; }

            /// <summary>
            /// <para>The number of alert rules that are skipped during the current processing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("skipped")]
            [Validation(Required=false)]
            public string Skipped { get; set; }

            /// <summary>
            /// <para>The number of alert rules that are successfully created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("success")]
            [Validation(Required=false)]
            public string Success { get; set; }

            /// <summary>
            /// <para>The total number of alert rules that enter the application process after conversion.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("total")]
            [Validation(Required=false)]
            public string Total { get; set; }

            /// <summary>
            /// <para>The number of existing alert rules that are successfully updated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("updated")]
            [Validation(Required=false)]
            public string Updated { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>18A2B3C4-123A-4B56-8C90-00ABCDEF0123</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
