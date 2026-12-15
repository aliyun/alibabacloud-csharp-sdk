// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class ResolveModelAmbiguity : TeaModel {
        /// <summary>
        /// <para>The list of candidate options. The structure is <b>determined by the type field</b>. Both structures include an id field (such as o1 or o2) for the caller to return the selection. When type is semantic, each item contains exactly four fields: id, label, description, and context. The context field is isomorphic to the top-level context in the response (<b>note that the candidate option itself is not the context, but a wrapper around it</b>). When type is data_source, each item contains exactly two fields: id and dataSource. The physical coordinates are embedded in the dataSource field (including region, project, and logstore) and <b>are not placed directly at the top level of the candidate option</b>. Each item is an <b>open object</b>. The server may add or remove fields as the semantic layer evolves. Read the fields as needed and tolerate unknown fields.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;id&quot;: &quot;o1&quot;, &quot;dataSource&quot;: {&quot;region&quot;: &quot;cn-hangzhou&quot;, &quot;project&quot;: &quot;order-logs-a&quot;, &quot;logstore&quot;: &quot;orders&quot;}}, {&quot;id&quot;: &quot;o2&quot;, &quot;dataSource&quot;: {&quot;region&quot;: &quot;cn-hangzhou&quot;, &quot;project&quot;: &quot;order-logs-b&quot;, &quot;logstore&quot;: &quot;orders&quot;}}]</para>
        /// </summary>
        [NameInMap("options")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Options { get; set; }

        /// <summary>
        /// <para>The clarification question for the caller. You can display this question directly to users or downstream agents to make a selection from the options.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Select the data source to use for this query</para>
        /// </summary>
        [NameInMap("question")]
        [Validation(Required=false)]
        public string Question { get; set; }

        /// <summary>
        /// <para>The ambiguity type. Valid values: semantic (the question semantically points to multiple candidate contexts) and data_source (the semantics are unique, but correspond to multiple physical data source coordinates). Note that the data_source value of this field is different from the dataSource field at the top level of the response.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>data_source</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
