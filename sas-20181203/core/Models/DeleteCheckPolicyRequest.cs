// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DeleteCheckPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The array of policies to delete.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("PolicyIds")]
        [Validation(Required=false)]
        public List<long?> PolicyIds { get; set; }

        /// <summary>
        /// <para>The policy type of the custom check item rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>STANDARD</b>: standard</description></item>
        /// <item><description><b>REQUIREMENT</b>: requirement</description></item>
        /// <item><description><b>SECTION</b>: section</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>STANDARD</para>
        /// </summary>
        [NameInMap("PolicyType")]
        [Validation(Required=false)]
        public string PolicyType { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
