// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sophonsoar20220728.Models
{
    public class DescribeExecutePlaybooksRequest : TeaModel {
        /// <summary>
        /// <para>The entity types of the playbook input parameters. To query multiple entity types, separate them with commas. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ip</b>: IP entity.</description></item>
        /// <item><description><b>file</b>: File entity.</description></item>
        /// <item><description><b>process</b>: Process entity.</description></item>
        /// <item><description><b>incident</b>: Incident entity.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ip,file,process,host</para>
        /// </summary>
        [NameInMap("InputMode")]
        [Validation(Required=false)]
        public string InputMode { get; set; }

        /// <summary>
        /// <para>The language of the request and response. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b> (default): Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The input parameter type of the playbook. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>template-ip</b>: IP request template.</description></item>
        /// <item><description><b>template-file</b>: File request template.</description></item>
        /// <item><description><b>template-process</b>: Process request template.</description></item>
        /// <item><description><b>custom</b>: Custom parameter.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>custom</para>
        /// </summary>
        [NameInMap("ParamType")]
        [Validation(Required=false)]
        public string ParamType { get; set; }

        /// <summary>
        /// <para>The name of the playbook. Fuzzy search is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo_test</para>
        /// </summary>
        [NameInMap("PlaybookName")]
        [Validation(Required=false)]
        public string PlaybookName { get; set; }

        /// <summary>
        /// <para>The UUID of the playbook.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribePlaybooks~~">DescribePlaybooks</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>f916b93e-e814-459f-9662-xxxxxx</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
