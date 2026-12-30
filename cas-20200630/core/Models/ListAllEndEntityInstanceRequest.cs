// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200630.Models
{
    public class ListAllEndEntityInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The page number of the instance list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return in this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token used to start the next query. If NextToken is empty, no more results are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1d2db86sca4384811e0b5e8707e68181f</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the parent instance.</para>
        /// <para>This parameter is actually required. If it is not provided, the API returns MissingParameter.ParentId (400).</para>
        /// <para>The resource type and acquisition method (console list) corresponding to this integer ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>37633</para>
        /// </summary>
        [NameInMap("ParentId")]
        [Validation(Required=false)]
        public long? ParentId { get; set; }

        /// <summary>
        /// <para>Specifies whether to include billing type information in the response. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Do not include.</description></item>
        /// <item><description><b>1</b>: Include.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>9</para>
        /// </summary>
        [NameInMap("RecursiveChildren")]
        [Validation(Required=false)]
        public int? RecursiveChildren { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return on each page during a paged query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("ShowSize")]
        [Validation(Required=false)]
        public int? ShowSize { get; set; }

    }

}
