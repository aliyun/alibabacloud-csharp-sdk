// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class PullLogsRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of log groups to return. Minimum value: 1. Maximum value: 1000.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>The cursor that indicates the start position from which to read data.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MTQ0NzMyOTQwMTEwMjEzMDkwNA</para>
        /// </summary>
        [NameInMap("cursor")]
        [Validation(Required=false)]
        public string Cursor { get; set; }

        /// <summary>
        /// <para>The end cursor that indicates the position at which to stop reading data. The data at this position is not included.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MTU1NzA1NzQwMTEwMjEzMDkwCg</para>
        /// </summary>
        [NameInMap("end_cursor")]
        [Validation(Required=false)]
        public string EndCursor { get; set; }

        /// <summary>
        /// <para>The filter statement in SPL syntax. For more information, see <a href="https://help.aliyun.com/document_detail/2536530.html">SPL instructions</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description>| where userId=&quot;123&quot;</description></item>
        /// </list>
        /// </summary>
        [NameInMap("query")]
        [Validation(Required=false)]
        public string Query { get; set; }

    }

}
