// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.PaiStudio20220112.Models
{
    public class ListNodeTypesResponseBody : TeaModel {
        /// <summary>
        /// <para>The collection of resource hypernode specifications.</para>
        /// </summary>
        [NameInMap("HyperNodeTypes")]
        [Validation(Required=false)]
        public List<NodeType> HyperNodeTypes { get; set; }

        /// <summary>
        /// <para>The collection of resource node specifications.</para>
        /// </summary>
        [NameInMap("NodeTypes")]
        [Validation(Required=false)]
        public List<NodeType> NodeTypes { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The node statistics information for the specification under the specified filter conditions.</para>
        /// </summary>
        [NameInMap("Statistics")]
        [Validation(Required=false)]
        public List<NodeTypeStatistic> Statistics { get; set; }

    }

}
