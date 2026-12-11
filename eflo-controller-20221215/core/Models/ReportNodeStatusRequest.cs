// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eflo_controller20221215.Models
{
    public class ReportNodeStatusRequest : TeaModel {
        /// <summary>
        /// <para>The detailed description of the issue.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GPU 0 reporting XID 79 (fallen off bus)</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The diagnosis type. Currently, only COMPREHENSIVE (comprehensive diagnosis) is supported. Specifying QUICK returns a 400 error (Only COMPREHENSIVE diagnosis type is supported). The actual supported values are subject to the server.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>COMPREHENSIVE</para>
        /// </summary>
        [NameInMap("DiagnosisType")]
        [Validation(Required=false)]
        public string DiagnosisType { get; set; }

        /// <summary>
        /// <para>The node ID. You can report multiple nodes at a time by separating node IDs with commas, such as e01-eowpxmsldd,e01-eowpxmslxx. A maximum of 20 nodes can be reported at a time. If only one ID is specified, a single node is reported.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e01-eowpxmsldd,e01-eowpxmslxx</para>
        /// </summary>
        [NameInMap("NodeId")]
        [Validation(Required=false)]
        public string NodeId { get; set; }

    }

}
