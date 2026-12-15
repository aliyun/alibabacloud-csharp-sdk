// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CreateThreadRequest : TeaModel {
        /// <summary>
        /// <para>The custom attributes of the thread. Both keys and values are strings. You can use them to tag the thread or carry business context.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;date&quot;:&quot;2026-08&quot;}</para>
        /// </summary>
        [NameInMap("attributes")]
        [Validation(Required=false)]
        public Dictionary<string, string> Attributes { get; set; }

        /// <summary>
        /// <para>The thread title. You do not need to specify this parameter during creation. The service automatically generates and maintains the thread title based on the conversation content. To customize the title, call UpdateThread after the thread is created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Troubleshoot abnormal order volume</para>
        /// </summary>
        [NameInMap("title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>The context variables of the thread, which are used to restrict the thread to the specified Simple Log Service resources.</para>
        /// </summary>
        [NameInMap("variables")]
        [Validation(Required=false)]
        public CreateThreadRequestVariables Variables { get; set; }
        public class CreateThreadRequestVariables : TeaModel {
            /// <summary>
            /// <para>The name of the Simple Log Service project associated with the thread.</para>
            /// 
            /// <b>Example:</b>
            /// <para>etl-dev</para>
            /// </summary>
            [NameInMap("project")]
            [Validation(Required=false)]
            public string Project { get; set; }

            /// <summary>
            /// <para>The name of the workspace associated with the thread.</para>
            /// 
            /// <b>Example:</b>
            /// <para>order-workspace</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

    }

}
