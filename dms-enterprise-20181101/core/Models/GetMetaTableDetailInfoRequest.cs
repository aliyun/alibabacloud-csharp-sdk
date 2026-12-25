// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class GetMetaTableDetailInfoRequest : TeaModel {
        /// <summary>
        /// <para>The user ID of the API caller.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345</para>
        /// </summary>
        [NameInMap("RealLoginUserUid")]
        [Validation(Required=false)]
        public string RealLoginUserUid { get; set; }

        /// <summary>
        /// <para>The GUID of the table in DMS.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description><para>For a logical database, call the <a href="https://help.aliyun.com/document_detail/141875.html">ListLogicTables</a> operation and set the ReturnGuid parameter to true.</para>
        /// </description></item>
        /// <item><description><para>For a physical database, call the <a href="https://help.aliyun.com/document_detail/141878.html">ListTables</a> operation and set the ReturnGuid parameter to true.</para>
        /// </description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>IDB_L_9032.db-test.yuyang_test</para>
        /// </summary>
        [NameInMap("TableGuid")]
        [Validation(Required=false)]
        public string TableGuid { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <remarks>
        /// <para>You can find the tenant ID by hovering over your profile picture in the upper-right corner of the console. For more information, see <a href="https://help.aliyun.com/document_detail/181330.html">View tenant information</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
