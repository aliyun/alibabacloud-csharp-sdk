// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetAssetsPropertyItemResponseBody : TeaModel {
        /// <summary>
        /// <para>The paging information for a paged query.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public GetAssetsPropertyItemResponseBodyPageInfo PageInfo { get; set; }
        public class GetAssetsPropertyItemResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of Asset Fingerprints aggregation entries displayed on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The current page number during paging in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The number of Asset Fingerprints aggregation entries returned per page during paging in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of Asset Fingerprints aggregation entries returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>45</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The collection of Asset Fingerprints aggregation entries.</para>
        /// </summary>
        [NameInMap("PropertyItems")]
        [Validation(Required=false)]
        public List<GetAssetsPropertyItemResponseBodyPropertyItems> PropertyItems { get; set; }
        public class GetAssetsPropertyItemResponseBodyPropertyItems : TeaModel {
            /// <summary>
            /// <para>The number of servers that correspond to the Asset Fingerprints aggregation item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>23</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The domain name.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>Biz</b> is set to <b>web_server</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>localhost</para>
            /// </summary>
            [NameInMap("Domain")]
            [Validation(Required=false)]
            public string Domain { get; set; }

            /// <summary>
            /// <para>The name of the AI tool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vllm</para>
            /// </summary>
            [NameInMap("MiddlewareName")]
            [Validation(Required=false)]
            public string MiddlewareName { get; set; }

            /// <summary>
            /// <para>The large model service name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Deepseek</para>
            /// </summary>
            [NameInMap("ModelName")]
            [Validation(Required=false)]
            public string ModelName { get; set; }

            /// <summary>
            /// <para>The name of the module.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>Biz</b> is set to <b>lkm</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>alihids</para>
            /// </summary>
            [NameInMap("ModuleName")]
            [Validation(Required=false)]
            public string ModuleName { get; set; }

            /// <summary>
            /// <para>The path of the startup item.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>Biz</b> is set to <b>autorun</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>C:/Program Files/****</para>
            /// </summary>
            [NameInMap("Path")]
            [Validation(Required=false)]
            public string Path { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>340D7FC4-D575-1661-8ACD-CFA7BE57****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
