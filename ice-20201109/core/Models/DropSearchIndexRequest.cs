// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class DropSearchIndexRequest : TeaModel {
        /// <summary>
        /// <para>The type of the index. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>mm: large model.</description></item>
        /// <item><description>face: face.</description></item>
        /// <item><description>aiLabel: smart tag.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mm</para>
        /// </summary>
        [NameInMap("IndexType")]
        [Validation(Required=false)]
        public string IndexType { get; set; }

        /// <summary>
        /// <para>The name of the search library.</para>
        /// <list type="bullet">
        /// <item><description>If you do not specify the search library name, the search index is created in the default search library of Intelligent Media Services (IMS) by default. Default value: ims-default-search-lib.</description></item>
        /// <item><description>You can also call the <a href="https://help.aliyun.com/document_detail/2584455.html">QuerySearchLib</a> operation to query existing search libraries.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>test1</para>
        /// </summary>
        [NameInMap("SearchLibName")]
        [Validation(Required=false)]
        public string SearchLibName { get; set; }

    }

}
