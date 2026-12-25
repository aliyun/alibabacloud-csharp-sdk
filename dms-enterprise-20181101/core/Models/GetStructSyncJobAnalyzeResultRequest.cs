// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class GetStructSyncJobAnalyzeResultRequest : TeaModel {
        /// <summary>
        /// <para>The comparison type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>CREATE_TABLE</b>: Create a table.</description></item>
        /// <item><description><b>ALTER_TABLE</b>: Modify a table.</description></item>
        /// <item><description><b>EQUAL_TABLE</b>: Identical tables.</description></item>
        /// <item><description><b>PASS_TABLE</b>: Skipped tables.</description></item>
        /// <item><description><b>NOT_COMPARE</b>: Tables to be analyzed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CREATE_TABLE</para>
        /// </summary>
        [NameInMap("CompareType")]
        [Validation(Required=false)]
        public string CompareType { get; set; }

        /// <summary>
        /// <para>The ticket ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1342355</para>
        /// </summary>
        [NameInMap("OrderId")]
        [Validation(Required=false)]
        public long? OrderId { get; set; }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <remarks>
        /// <para>You can obtain the tenant ID by moving the pointer over the profile picture in the upper-right corner of the console. For more information, see <a href="https://help.aliyun.com/document_detail/181330.html">View tenant information</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
