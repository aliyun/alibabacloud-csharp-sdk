// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class UpdateTableBusinessMetadataRequest : TeaModel {
        /// <summary>
        /// <para>The custom attribute values. The key is the custom attribute identifier, and the value is an array with at most one element. An empty array indicates that the attribute value is deleted. Passing this parameter without Readme prevents the readme from being cleared. An empty object indicates that custom attributes are not updated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;biz_owner&quot;:[&quot;Zhang San&quot;]}</para>
        /// </summary>
        [NameInMap("CustomAttributes")]
        [Validation(Required=false)]
        public Dictionary<string, List<string>> CustomAttributes { get; set; }

        /// <summary>
        /// <para>The ID of the table. For more information about the format, see the response of the ListTables operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>maxcompute-table:::project_name:[schema_name]:table_name</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The readme of the table. Rich text format is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <h2>introduction</h2>
        /// </summary>
        [NameInMap("Readme")]
        [Validation(Required=false)]
        public string Readme { get; set; }

    }

}
