// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class ListInstanceIndicesRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to retrieve all indexes. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: Returns the list of indexes, including system indexes.</para>
        /// </description></item>
        /// <item><description><para>false: Returns the list of indexes, excluding system indexes. This is the default value.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("all")]
        [Validation(Required=false)]
        public bool? All { get; set; }

        /// <summary>
        /// <para>Specifies whether to view only managed indexes. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: Views only managed indexes.</para>
        /// </description></item>
        /// <item><description><para>false: Views all indexes. This is the default value.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("isManaged")]
        [Validation(Required=false)]
        public bool? IsManaged { get; set; }

        /// <summary>
        /// <para>Specifies whether to view only OpenStore cold-phase indexes. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: Views only OpenStore cold-phase indexes.</para>
        /// </description></item>
        /// <item><description><para>false: Views all indexes. This is the default value.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("isOpenstore")]
        [Validation(Required=false)]
        public bool? IsOpenstore { get; set; }

        /// <summary>
        /// <para>The name of the index. Fuzzy matching is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>log-0001</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("page")]
        [Validation(Required=false)]
        public int? Page { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page in a paging query. Maximum value: 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>15</para>
        /// </summary>
        [NameInMap("size")]
        [Validation(Required=false)]
        public int? Size { get; set; }

    }

}
