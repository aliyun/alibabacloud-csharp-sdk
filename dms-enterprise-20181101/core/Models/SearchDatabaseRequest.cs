// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class SearchDatabaseRequest : TeaModel {
        /// <summary>
        /// <para>The type of the database. For valid values, see <a href="https://help.aliyun.com/document_detail/198106.html">DbType parameter description</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MYSQL</para>
        /// </summary>
        [NameInMap("DbType")]
        [Validation(Required=false)]
        public string DbType { get; set; }

        /// <summary>
        /// <para>The environment type of the database. For more information, see <a href="https://help.aliyun.com/document_detail/163309.html">Instance environments</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("EnvType")]
        [Validation(Required=false)]
        public string EnvType { get; set; }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud account UID of the user who actually calls the API operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21400447956867****</para>
        /// </summary>
        [NameInMap("RealLoginUserUid")]
        [Validation(Required=false)]
        public string RealLoginUserUid { get; set; }

        /// <summary>
        /// <para>The keyword used to search for database names.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testdb</para>
        /// </summary>
        [NameInMap("SearchKey")]
        [Validation(Required=false)]
        public string SearchKey { get; set; }

        /// <summary>
        /// <para>The permission scope. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>HAS_PERMSSION</b>: Databases on which you have permissions.</description></item>
        /// <item><description><b>OWNER</b>: Databases that you own.</description></item>
        /// <item><description><b>MY_FOCUS</b>: Databases that you follow.</description></item>
        /// <item><description><b>UNKNOWN</b>: No limit.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>HAS_PERMSSION</para>
        /// </summary>
        [NameInMap("SearchRange")]
        [Validation(Required=false)]
        public string SearchRange { get; set; }

        /// <summary>
        /// <para>The search target. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>DB</b>: No limit. Physical and logical databases are not distinguished.</description></item>
        /// <item><description><b>SINGLE_DB</b>: Physical databases.</description></item>
        /// <item><description><b>LOGIC_DB</b>: Logical databases.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SINGLE_DB</para>
        /// </summary>
        [NameInMap("SearchTarget")]
        [Validation(Required=false)]
        public string SearchTarget { get; set; }

        /// <summary>
        /// <para>The tenant ID. You can call the <a href="https://help.aliyun.com/document_detail/198073.html">GetUserActiveTenant</a> operation to obtain the value of this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
