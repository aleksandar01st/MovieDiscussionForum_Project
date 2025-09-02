<?xml version="1.0" encoding="utf-8"?>
<serviceModel xmlns:xsd="http://www.w3.org/2001/XMLSchema" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" name="MovieDiscussionForumService" generation="1" functional="0" release="0" Id="977f4843-e3a9-4380-bbed-0dc8b61b7a23" dslVersion="1.2.0.0" xmlns="http://schemas.microsoft.com/dsltools/RDSM">
  <groups>
    <group name="MovieDiscussionForumServiceGroup" generation="1" functional="0" release="0">
      <componentports>
        <inPort name="HealthStatusRole:Endpoint1" protocol="http">
          <inToChannel>
            <lBChannelMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/LB:HealthStatusRole:Endpoint1" />
          </inToChannel>
        </inPort>
        <inPort name="MovieDiscussionServiceRole:Endpoint1" protocol="http">
          <inToChannel>
            <lBChannelMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/LB:MovieDiscussionServiceRole:Endpoint1" />
          </inToChannel>
        </inPort>
      </componentports>
      <settings>
        <aCS name="HealthMonitoringServiceRole:DataConnectionString" defaultValue="">
          <maps>
            <mapMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MapHealthMonitoringServiceRole:DataConnectionString" />
          </maps>
        </aCS>
        <aCS name="HealthMonitoringServiceRole:Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" defaultValue="">
          <maps>
            <mapMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MapHealthMonitoringServiceRole:Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" />
          </maps>
        </aCS>
        <aCS name="HealthMonitoringServiceRoleInstances" defaultValue="[1,1,1]">
          <maps>
            <mapMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MapHealthMonitoringServiceRoleInstances" />
          </maps>
        </aCS>
        <aCS name="HealthStatusRole:DataConnectionString" defaultValue="">
          <maps>
            <mapMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MapHealthStatusRole:DataConnectionString" />
          </maps>
        </aCS>
        <aCS name="HealthStatusRole:Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" defaultValue="">
          <maps>
            <mapMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MapHealthStatusRole:Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" />
          </maps>
        </aCS>
        <aCS name="HealthStatusRoleInstances" defaultValue="[1,1,1]">
          <maps>
            <mapMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MapHealthStatusRoleInstances" />
          </maps>
        </aCS>
        <aCS name="MovieDiscussionServiceRole:DataConnectionString" defaultValue="">
          <maps>
            <mapMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MapMovieDiscussionServiceRole:DataConnectionString" />
          </maps>
        </aCS>
        <aCS name="MovieDiscussionServiceRole:Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" defaultValue="">
          <maps>
            <mapMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MapMovieDiscussionServiceRole:Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" />
          </maps>
        </aCS>
        <aCS name="MovieDiscussionServiceRoleInstances" defaultValue="[1,1,1]">
          <maps>
            <mapMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MapMovieDiscussionServiceRoleInstances" />
          </maps>
        </aCS>
        <aCS name="NotificationServiceRole:DataConnectionString" defaultValue="">
          <maps>
            <mapMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MapNotificationServiceRole:DataConnectionString" />
          </maps>
        </aCS>
        <aCS name="NotificationServiceRole:Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" defaultValue="">
          <maps>
            <mapMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MapNotificationServiceRole:Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" />
          </maps>
        </aCS>
        <aCS name="NotificationServiceRoleInstances" defaultValue="[1,1,1]">
          <maps>
            <mapMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MapNotificationServiceRoleInstances" />
          </maps>
        </aCS>
      </settings>
      <channels>
        <lBChannel name="LB:HealthStatusRole:Endpoint1">
          <toPorts>
            <inPortMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/HealthStatusRole/Endpoint1" />
          </toPorts>
        </lBChannel>
        <lBChannel name="LB:MovieDiscussionServiceRole:Endpoint1">
          <toPorts>
            <inPortMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MovieDiscussionServiceRole/Endpoint1" />
          </toPorts>
        </lBChannel>
        <sFSwitchChannel name="SW:NotificationServiceRole:HealthMonitoring">
          <toPorts>
            <inPortMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/NotificationServiceRole/HealthMonitoring" />
          </toPorts>
        </sFSwitchChannel>
      </channels>
      <maps>
        <map name="MapHealthMonitoringServiceRole:DataConnectionString" kind="Identity">
          <setting>
            <aCSMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/HealthMonitoringServiceRole/DataConnectionString" />
          </setting>
        </map>
        <map name="MapHealthMonitoringServiceRole:Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" kind="Identity">
          <setting>
            <aCSMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/HealthMonitoringServiceRole/Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" />
          </setting>
        </map>
        <map name="MapHealthMonitoringServiceRoleInstances" kind="Identity">
          <setting>
            <sCSPolicyIDMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/HealthMonitoringServiceRoleInstances" />
          </setting>
        </map>
        <map name="MapHealthStatusRole:DataConnectionString" kind="Identity">
          <setting>
            <aCSMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/HealthStatusRole/DataConnectionString" />
          </setting>
        </map>
        <map name="MapHealthStatusRole:Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" kind="Identity">
          <setting>
            <aCSMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/HealthStatusRole/Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" />
          </setting>
        </map>
        <map name="MapHealthStatusRoleInstances" kind="Identity">
          <setting>
            <sCSPolicyIDMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/HealthStatusRoleInstances" />
          </setting>
        </map>
        <map name="MapMovieDiscussionServiceRole:DataConnectionString" kind="Identity">
          <setting>
            <aCSMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MovieDiscussionServiceRole/DataConnectionString" />
          </setting>
        </map>
        <map name="MapMovieDiscussionServiceRole:Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" kind="Identity">
          <setting>
            <aCSMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MovieDiscussionServiceRole/Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" />
          </setting>
        </map>
        <map name="MapMovieDiscussionServiceRoleInstances" kind="Identity">
          <setting>
            <sCSPolicyIDMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MovieDiscussionServiceRoleInstances" />
          </setting>
        </map>
        <map name="MapNotificationServiceRole:DataConnectionString" kind="Identity">
          <setting>
            <aCSMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/NotificationServiceRole/DataConnectionString" />
          </setting>
        </map>
        <map name="MapNotificationServiceRole:Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" kind="Identity">
          <setting>
            <aCSMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/NotificationServiceRole/Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" />
          </setting>
        </map>
        <map name="MapNotificationServiceRoleInstances" kind="Identity">
          <setting>
            <sCSPolicyIDMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/NotificationServiceRoleInstances" />
          </setting>
        </map>
      </maps>
      <components>
        <groupHascomponents>
          <role name="HealthMonitoringServiceRole" generation="1" functional="0" release="0" software="C:\Users\Aleksandar Stankovic\Cloud_Project\Cloud_Project\MovieDiscussionForum\Backend\MovieDiscussionForumService\csx\Debug\roles\HealthMonitoringServiceRole" entryPoint="base\x64\WaHostBootstrapper.exe" parameters="base\x64\WaWorkerHost.exe " memIndex="-1" hostingEnvironment="consoleroleadmin" hostingEnvironmentVersion="2">
            <componentports>
              <outPort name="NotificationServiceRole:HealthMonitoring" protocol="tcp">
                <outToChannel>
                  <sFSwitchChannelMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/SW:NotificationServiceRole:HealthMonitoring" />
                </outToChannel>
              </outPort>
            </componentports>
            <settings>
              <aCS name="DataConnectionString" defaultValue="" />
              <aCS name="Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" defaultValue="" />
              <aCS name="__ModelData" defaultValue="&lt;m role=&quot;HealthMonitoringServiceRole&quot; xmlns=&quot;urn:azure:m:v1&quot;&gt;&lt;r name=&quot;HealthMonitoringServiceRole&quot; /&gt;&lt;r name=&quot;HealthStatusRole&quot;&gt;&lt;e name=&quot;Endpoint1&quot; /&gt;&lt;/r&gt;&lt;r name=&quot;MovieDiscussionServiceRole&quot;&gt;&lt;e name=&quot;Endpoint1&quot; /&gt;&lt;/r&gt;&lt;r name=&quot;NotificationServiceRole&quot;&gt;&lt;e name=&quot;HealthMonitoring&quot; /&gt;&lt;/r&gt;&lt;/m&gt;" />
            </settings>
            <resourcereferences>
              <resourceReference name="DiagnosticStore" defaultAmount="[4096,4096,4096]" defaultSticky="true" kind="Directory" />
              <resourceReference name="EventStore" defaultAmount="[1000,1000,1000]" defaultSticky="false" kind="LogStore" />
            </resourcereferences>
          </role>
          <sCSPolicy>
            <sCSPolicyIDMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/HealthMonitoringServiceRoleInstances" />
            <sCSPolicyUpdateDomainMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/HealthMonitoringServiceRoleUpgradeDomains" />
            <sCSPolicyFaultDomainMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/HealthMonitoringServiceRoleFaultDomains" />
          </sCSPolicy>
        </groupHascomponents>
        <groupHascomponents>
          <role name="HealthStatusRole" generation="1" functional="0" release="0" software="C:\Users\Aleksandar Stankovic\Cloud_Project\Cloud_Project\MovieDiscussionForum\Backend\MovieDiscussionForumService\csx\Debug\roles\HealthStatusRole" entryPoint="base\x64\WaHostBootstrapper.exe" parameters="base\x64\WaIISHost.exe " memIndex="-1" hostingEnvironment="frontendadmin" hostingEnvironmentVersion="2">
            <componentports>
              <inPort name="Endpoint1" protocol="http" portRanges="8081" />
              <outPort name="NotificationServiceRole:HealthMonitoring" protocol="tcp">
                <outToChannel>
                  <sFSwitchChannelMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/SW:NotificationServiceRole:HealthMonitoring" />
                </outToChannel>
              </outPort>
            </componentports>
            <settings>
              <aCS name="DataConnectionString" defaultValue="" />
              <aCS name="Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" defaultValue="" />
              <aCS name="__ModelData" defaultValue="&lt;m role=&quot;HealthStatusRole&quot; xmlns=&quot;urn:azure:m:v1&quot;&gt;&lt;r name=&quot;HealthMonitoringServiceRole&quot; /&gt;&lt;r name=&quot;HealthStatusRole&quot;&gt;&lt;e name=&quot;Endpoint1&quot; /&gt;&lt;/r&gt;&lt;r name=&quot;MovieDiscussionServiceRole&quot;&gt;&lt;e name=&quot;Endpoint1&quot; /&gt;&lt;/r&gt;&lt;r name=&quot;NotificationServiceRole&quot;&gt;&lt;e name=&quot;HealthMonitoring&quot; /&gt;&lt;/r&gt;&lt;/m&gt;" />
            </settings>
            <resourcereferences>
              <resourceReference name="DiagnosticStore" defaultAmount="[4096,4096,4096]" defaultSticky="true" kind="Directory" />
              <resourceReference name="EventStore" defaultAmount="[1000,1000,1000]" defaultSticky="false" kind="LogStore" />
            </resourcereferences>
          </role>
          <sCSPolicy>
            <sCSPolicyIDMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/HealthStatusRoleInstances" />
            <sCSPolicyUpdateDomainMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/HealthStatusRoleUpgradeDomains" />
            <sCSPolicyFaultDomainMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/HealthStatusRoleFaultDomains" />
          </sCSPolicy>
        </groupHascomponents>
        <groupHascomponents>
          <role name="MovieDiscussionServiceRole" generation="1" functional="0" release="0" software="C:\Users\Aleksandar Stankovic\Cloud_Project\Cloud_Project\MovieDiscussionForum\Backend\MovieDiscussionForumService\csx\Debug\roles\MovieDiscussionServiceRole" entryPoint="base\x64\WaHostBootstrapper.exe" parameters="base\x64\WaIISHost.exe " memIndex="-1" hostingEnvironment="frontendadmin" hostingEnvironmentVersion="2">
            <componentports>
              <inPort name="Endpoint1" protocol="http" portRanges="8080" />
              <outPort name="NotificationServiceRole:HealthMonitoring" protocol="tcp">
                <outToChannel>
                  <sFSwitchChannelMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/SW:NotificationServiceRole:HealthMonitoring" />
                </outToChannel>
              </outPort>
            </componentports>
            <settings>
              <aCS name="DataConnectionString" defaultValue="" />
              <aCS name="Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" defaultValue="" />
              <aCS name="__ModelData" defaultValue="&lt;m role=&quot;MovieDiscussionServiceRole&quot; xmlns=&quot;urn:azure:m:v1&quot;&gt;&lt;r name=&quot;HealthMonitoringServiceRole&quot; /&gt;&lt;r name=&quot;HealthStatusRole&quot;&gt;&lt;e name=&quot;Endpoint1&quot; /&gt;&lt;/r&gt;&lt;r name=&quot;MovieDiscussionServiceRole&quot;&gt;&lt;e name=&quot;Endpoint1&quot; /&gt;&lt;/r&gt;&lt;r name=&quot;NotificationServiceRole&quot;&gt;&lt;e name=&quot;HealthMonitoring&quot; /&gt;&lt;/r&gt;&lt;/m&gt;" />
            </settings>
            <resourcereferences>
              <resourceReference name="DiagnosticStore" defaultAmount="[4096,4096,4096]" defaultSticky="true" kind="Directory" />
              <resourceReference name="EventStore" defaultAmount="[1000,1000,1000]" defaultSticky="false" kind="LogStore" />
            </resourcereferences>
          </role>
          <sCSPolicy>
            <sCSPolicyIDMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MovieDiscussionServiceRoleInstances" />
            <sCSPolicyUpdateDomainMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MovieDiscussionServiceRoleUpgradeDomains" />
            <sCSPolicyFaultDomainMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MovieDiscussionServiceRoleFaultDomains" />
          </sCSPolicy>
        </groupHascomponents>
        <groupHascomponents>
          <role name="NotificationServiceRole" generation="1" functional="0" release="0" software="C:\Users\Aleksandar Stankovic\Cloud_Project\Cloud_Project\MovieDiscussionForum\Backend\MovieDiscussionForumService\csx\Debug\roles\NotificationServiceRole" entryPoint="base\x64\WaHostBootstrapper.exe" parameters="base\x64\WaWorkerHost.exe " memIndex="-1" hostingEnvironment="consoleroleadmin" hostingEnvironmentVersion="2">
            <componentports>
              <inPort name="HealthMonitoring" protocol="tcp" />
              <outPort name="NotificationServiceRole:HealthMonitoring" protocol="tcp">
                <outToChannel>
                  <sFSwitchChannelMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/SW:NotificationServiceRole:HealthMonitoring" />
                </outToChannel>
              </outPort>
            </componentports>
            <settings>
              <aCS name="DataConnectionString" defaultValue="" />
              <aCS name="Microsoft.WindowsAzure.Plugins.Diagnostics.ConnectionString" defaultValue="" />
              <aCS name="__ModelData" defaultValue="&lt;m role=&quot;NotificationServiceRole&quot; xmlns=&quot;urn:azure:m:v1&quot;&gt;&lt;r name=&quot;HealthMonitoringServiceRole&quot; /&gt;&lt;r name=&quot;HealthStatusRole&quot;&gt;&lt;e name=&quot;Endpoint1&quot; /&gt;&lt;/r&gt;&lt;r name=&quot;MovieDiscussionServiceRole&quot;&gt;&lt;e name=&quot;Endpoint1&quot; /&gt;&lt;/r&gt;&lt;r name=&quot;NotificationServiceRole&quot;&gt;&lt;e name=&quot;HealthMonitoring&quot; /&gt;&lt;/r&gt;&lt;/m&gt;" />
            </settings>
            <resourcereferences>
              <resourceReference name="DiagnosticStore" defaultAmount="[4096,4096,4096]" defaultSticky="true" kind="Directory" />
              <resourceReference name="EventStore" defaultAmount="[1000,1000,1000]" defaultSticky="false" kind="LogStore" />
            </resourcereferences>
          </role>
          <sCSPolicy>
            <sCSPolicyIDMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/NotificationServiceRoleInstances" />
            <sCSPolicyUpdateDomainMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/NotificationServiceRoleUpgradeDomains" />
            <sCSPolicyFaultDomainMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/NotificationServiceRoleFaultDomains" />
          </sCSPolicy>
        </groupHascomponents>
      </components>
      <sCSPolicy>
        <sCSPolicyUpdateDomain name="MovieDiscussionServiceRoleUpgradeDomains" defaultPolicy="[5,5,5]" />
        <sCSPolicyUpdateDomain name="HealthStatusRoleUpgradeDomains" defaultPolicy="[5,5,5]" />
        <sCSPolicyUpdateDomain name="NotificationServiceRoleUpgradeDomains" defaultPolicy="[5,5,5]" />
        <sCSPolicyUpdateDomain name="HealthMonitoringServiceRoleUpgradeDomains" defaultPolicy="[5,5,5]" />
        <sCSPolicyFaultDomain name="HealthMonitoringServiceRoleFaultDomains" defaultPolicy="[2,2,2]" />
        <sCSPolicyFaultDomain name="HealthStatusRoleFaultDomains" defaultPolicy="[2,2,2]" />
        <sCSPolicyFaultDomain name="MovieDiscussionServiceRoleFaultDomains" defaultPolicy="[2,2,2]" />
        <sCSPolicyFaultDomain name="NotificationServiceRoleFaultDomains" defaultPolicy="[2,2,2]" />
        <sCSPolicyID name="HealthMonitoringServiceRoleInstances" defaultPolicy="[1,1,1]" />
        <sCSPolicyID name="HealthStatusRoleInstances" defaultPolicy="[1,1,1]" />
        <sCSPolicyID name="MovieDiscussionServiceRoleInstances" defaultPolicy="[1,1,1]" />
        <sCSPolicyID name="NotificationServiceRoleInstances" defaultPolicy="[1,1,1]" />
      </sCSPolicy>
    </group>
  </groups>
  <implements>
    <implementation Id="c6edf6b3-13e6-4c2c-862d-918177ecb456" ref="Microsoft.RedDog.Contract\ServiceContract\MovieDiscussionForumServiceContract@ServiceDefinition">
      <interfacereferences>
        <interfaceReference Id="2797c1e5-b639-44ee-a63a-c454e1b0d5ad" ref="Microsoft.RedDog.Contract\Interface\HealthStatusRole:Endpoint1@ServiceDefinition">
          <inPort>
            <inPortMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/HealthStatusRole:Endpoint1" />
          </inPort>
        </interfaceReference>
        <interfaceReference Id="7190e196-fa9c-4b3d-a1a7-8ea802bbf58d" ref="Microsoft.RedDog.Contract\Interface\MovieDiscussionServiceRole:Endpoint1@ServiceDefinition">
          <inPort>
            <inPortMoniker name="/MovieDiscussionForumService/MovieDiscussionForumServiceGroup/MovieDiscussionServiceRole:Endpoint1" />
          </inPort>
        </interfaceReference>
      </interfacereferences>
    </implementation>
  </implements>
</serviceModel>