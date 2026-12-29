// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpGetTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of categories and recognition models of the built-in template. Each record is categorized by CategoryType.</para>
        /// </summary>
        [NameInMap("CategoryList")]
        [Validation(Required=false)]
        public List<SddpGetTemplateResponseBodyCategoryList> CategoryList { get; set; }
        public class SddpGetTemplateResponseBodyCategoryList : TeaModel {
            /// <summary>
            /// <para>The record type in the template tree. <c>0</c> indicates a category node used to organize models. <c>1</c> indicates a model that performs recognition. Only model IDs can be passed to SddpUpdateTemplateRuleStatus.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CategoryType")]
            [Validation(Required=false)]
            public int? CategoryType { get; set; }

            /// <summary>
            /// <para>The hit threshold configuration of the model, returned as a JSON object string. OSS object recognition primarily reads the unstructuredAsset field.</para>
            /// <table>
            /// <thead>
            /// <tr>
            /// <th>Key</th>
            /// <th>JSON type</th>
            /// <th>Description</th>
            /// </tr>
            /// </thead>
            /// <tbody><tr>
            /// <td><c>unstructuredAsset</c></td>
            /// <td>integer</td>
            /// <td>The minimum number of hits for unstructured assets. For example, if the value is 3, the threshold is 3 hits.</td>
            /// </tr>
            /// <tr>
            /// <td><c>structuredAsset</c></td>
            /// <td>number</td>
            /// <td>The hit ratio for structured assets that may be provided in a shared model, ranging from 0 to 1. For example, 0.01 indicates 1%.</td>
            /// </tr>
            /// </tbody></table>
            /// <pre><code class="language-json">{
            ///   &quot;unstructuredAsset&quot;: 3,
            ///   &quot;structuredAsset&quot;: 0.01
            /// }
            /// </c></pre>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;unstructuredAsset&quot;:1}</para>
            /// </summary>
            [NameInMap("Confidence")]
            [Validation(Required=false)]
            public string Confidence { get; set; }

            /// <summary>
            /// <para>The description of the category or recognition model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Identifies email addresses in files</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The last modification time of the category or model record, as a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797552000000</para>
            /// </summary>
            [NameInMap("GmtModified")]
            [Validation(Required=false)]
            public long? GmtModified { get; set; }

            /// <summary>
            /// <para>The ID of the category or recognition model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2601</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The names of the built-in rules associated with the recognition model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Email address</para>
            /// </summary>
            [NameInMap("IdentificationRuleNames")]
            [Validation(Required=false)]
            public string IdentificationRuleNames { get; set; }

            /// <summary>
            /// <para>The AI recognition switch. A value of <c>1</c> indicates that AI recognition is enabled for the model. A value of <c>0</c> indicates that AI recognition is disabled. The model switch is managed separately by the Status parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("LlmStatus")]
            [Validation(Required=false)]
            public int? LlmStatus { get; set; }

            /// <summary>
            /// <para>The name of the category or recognition model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Email address</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The ID of the parent category.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2600</para>
            /// </summary>
            [NameInMap("ParentCategoryId")]
            [Validation(Required=false)]
            public long? ParentCategoryId { get; set; }

            /// <summary>
            /// <para>The risk level ID. ID <c>1</c> corresponds to <c>S0</c>, and IDs <c>2</c> to <c>11</c> correspond to <c>S1</c> through <c>S10</c> in sequence. A larger number indicates a higher risk level. This level represents the risk associated with a model hit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("RiskLevelId")]
            [Validation(Required=false)]
            public long? RiskLevelId { get; set; }

            /// <summary>
            /// <para>The model switch. A value of <c>1</c> indicates that the model is enabled for recognition. A value of <c>0</c> indicates that the model is disabled. You can use this parameter to adjust the data categories covered by the fixed OSS recognition template.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the request. You can use this ID to query call records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C1D2A98-8B6C-4213-9139-861EDF84EE39</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
