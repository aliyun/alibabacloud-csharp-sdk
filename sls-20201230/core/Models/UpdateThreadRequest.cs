// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class UpdateThreadRequest : TeaModel {
        /// <summary>
        /// <para>The updated custom attributes of the thread. Both keys and values are strings.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;date&quot;:&quot;2026-08&quot;}</para>
        /// </summary>
        [NameInMap("attributes")]
        [Validation(Required=false)]
        public Dictionary<string, string> Attributes { get; set; }

        /// <summary>
        /// <para>The updated status of the thread. The valid values are the same as those of the status response parameter. For example, you can set this parameter to archived to archive the thread.</para>
        /// 
        /// <b>Example:</b>
        /// <para>archived</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The updated title of the thread.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order exception cause analysis</para>
        /// </summary>
        [NameInMap("title")]
        [Validation(Required=false)]
        public string Title { get; set; }

    }

}
